using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Beauo.DesignTokens.Generator;

internal static partial class Program
{
    private static readonly HashSet<string> CSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char",
        "checked", "class", "const", "continue", "decimal", "default", "delegate",
        "do", "double", "else", "enum", "event", "explicit", "extern", "false",
        "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit",
        "in", "int", "interface", "internal", "is", "lock", "long", "namespace",
        "new", "null", "object", "operator", "out", "override", "params", "private",
        "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw",
        "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort",
        "using", "virtual", "void", "volatile", "while"
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static int Main(string[] args)
    {
        if (args.Length != 3)
        {
            Console.Error.WriteLine(
                "Usage: Beauo.DesignTokens.Generator <manifest.json> <output.cs> <output.scss>");
            return 2;
        }

        try
        {
            var manifest = JsonSerializer.Deserialize<TokenManifest>(
                File.ReadAllText(args[0]),
                JsonOptions) ?? throw new InvalidDataException("The token manifest is empty.");

            Validate(manifest);
            WriteIfChanged(args[1], GenerateCSharp(manifest));
            WriteIfChanged(args[2], GenerateSass(manifest));
            return 0;
        }
        catch (JsonException exception)
        {
            Console.Error.WriteLine($"Invalid token manifest JSON: {exception.Message}");
            return 1;
        }
        catch (InvalidDataException exception)
        {
            Console.Error.WriteLine($"Invalid token manifest: {exception.Message}");
            return 1;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"Unable to read or write token artifacts: {exception.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine($"Unable to access token artifacts: {exception.Message}");
            return 1;
        }
    }

    private static void Validate(TokenManifest manifest)
    {
        if (manifest.Classes.Count == 0)
        {
            throw new InvalidDataException("'classes' must contain at least one token.");
        }

        var classNames = new HashSet<string>(StringComparer.Ordinal);
        var members = new HashSet<string>(StringComparer.Ordinal);

        foreach (var token in manifest.Classes)
        {
            ValidateMember(token.Type, token.Member, members);
            ValidateCssIdentifier(token.Value, $"class '{token.Type}.{token.Member}'");
            AddUnique(classNames, token.Value, "CSS class");

            if ((token.StyleProperty is null) != (token.StyleValue is null))
            {
                throw new InvalidDataException(
                    $"Class '{token.Type}.{token.Member}' must define both styleProperty and styleValue, or neither.");
            }

            if (token.StyleProperty is not null)
            {
                ValidateCssIdentifier(token.StyleProperty, $"style property for '{token.Type}.{token.Member}'");
                ValidateSassValue(token.StyleValue!, $"style value for '{token.Type}.{token.Member}'");
            }
        }

        foreach (var token in manifest.Variables)
        {
            ValidateMember(token.Type, token.Member, members);
            ValidateCssIdentifier(token.Prefix, $"prefix for '{token.Type}.{token.Member}'");
            ValidateCssTokenSuffix(token.Value, $"variable '{token.Type}.{token.Member}'");

            if (token.ClassName is null)
            {
                throw new InvalidDataException(
                    $"Variable '{token.Type}.{token.Member}' must define its CSS class name.");
            }

            ValidateCssIdentifier(token.ClassName, $"class for '{token.Type}.{token.Member}'");
            AddUnique(classNames, token.ClassName, "CSS class");
        }

        foreach (var token in manifest.Properties)
        {
            ValidateCSharpIdentifier(token.Member, "CSS property member");
            ValidateCssIdentifier(token.Value, $"CSS property '{token.Member}'");
        }

        EnsureUnique(manifest.Properties.Select(token => token.Member), "CSS property member");
        EnsureUnique(manifest.Properties.Select(token => token.Value), "CSS property");
        EnsureUnique(
            manifest.Variables.Select(token => $"{token.Type}:{token.Prefix}-{token.Value}"),
            "CSS custom property within a token type");
        foreach (var group in manifest.Variables.GroupBy(token => token.Type, StringComparer.Ordinal))
        {
            if (group.Select(token => token.Prefix).Distinct(StringComparer.Ordinal).Skip(1).Any())
            {
                throw new InvalidDataException(
                    $"All variables in '{group.Key}' must share the same custom-property prefix.");
            }
        }

        var variableMembers = manifest.Variables
            .Select(token => $"{token.Type}.{token.Member}")
            .ToHashSet(StringComparer.Ordinal);

        foreach (var token in manifest.Variables.Where(token => token.Accent is not null))
        {
            if (!variableMembers.Contains($"FgColorVar.{token.Accent}"))
            {
                throw new InvalidDataException(
                    $"Unknown foreground color '{token.Accent}' referenced by '{token.Type}.{token.Member}'.");
            }
        }

        foreach (var spacing in manifest.SpacingSizes)
        {
            ValidateCssTokenSuffix(spacing.Name, "spacing size");
            ValidateSassValue(spacing.Minimum, $"minimum for spacing '{spacing.Name}'");
            ValidateSassValue(spacing.Fluid, $"fluid value for spacing '{spacing.Name}'");
            ValidateSassValue(spacing.Maximum, $"maximum for spacing '{spacing.Name}'");
        }

        EnsureUnique(manifest.SpacingSizes.Select(spacing => spacing.Name), "spacing size");
        var spacingNames = manifest.SpacingSizes.Select(spacing => spacing.Name).ToHashSet(StringComparer.Ordinal);

        foreach (var color in manifest.Colors)
        {
            ValidateCssIdentifier(color.Name, "color name");
            if (color.Rgb is not { Length: 3 } ||
                color.Rgb.Any(channel => channel is < 0 or > 255))
            {
                throw new InvalidDataException(
                    $"Color '{color.Name}' must define exactly three RGB channels between 0 and 255.");
            }
        }

        EnsureUnique(manifest.Colors.Select(color => color.Name), "color name");
        var colorNames = manifest.Colors.Select(color => color.Name).ToHashSet(StringComparer.Ordinal);

        foreach (var semanticColor in manifest.SemanticColors)
        {
            ValidateCssIdentifier(semanticColor.Name, "semantic color name");
            if (!colorNames.Contains(semanticColor.Light) || !colorNames.Contains(semanticColor.Dark))
            {
                throw new InvalidDataException(
                    $"Semantic color '{semanticColor.Name}' must reference existing light and dark palette colors.");
            }

            if (!manifest.Variables.Any(token =>
                    (token.Type == "FgColorVar" || token.Type == "BgColorVar") &&
                    token.Value == semanticColor.Name))
            {
                throw new InvalidDataException(
                    $"Semantic color '{semanticColor.Name}' must be exposed by a foreground or background color token.");
            }
        }

        EnsureUnique(manifest.SemanticColors.Select(color => color.Name), "semantic color name");
        var semanticColorNames = manifest.SemanticColors
            .Select(color => color.Name)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var colorVariable in manifest.Variables.Where(
                     token => token.Type is "FgColorVar" or "BgColorVar"))
        {
            if (!colorNames.Contains(colorVariable.Value) && !semanticColorNames.Contains(colorVariable.Value))
            {
                throw new InvalidDataException(
                    $"Color variable '{colorVariable.Type}.{colorVariable.Member}' must reference a palette or semantic color.");
            }
        }

        foreach (var prefix in manifest.UtilityPrefixes)
        {
            ValidateCSharpIdentifier(prefix.Name, "utility prefix name");
            ValidateCssIdentifier(prefix.Value, $"utility prefix '{prefix.Name}'");
        }

        EnsureUnique(manifest.UtilityPrefixes.Select(prefix => prefix.Name), "utility prefix name");
        var gapPrefix = manifest.UtilityPrefixes.SingleOrDefault(prefix => prefix.Name == "gap")
            ?? throw new InvalidDataException("The utilityPrefixes manifest must define the 'gap' prefix.");

        foreach (var gap in manifest.Classes.Where(token => token.Type == "GapClass"))
        {
            var prefix = $"{gapPrefix.Value}-";
            if (!gap.Value.StartsWith(prefix, StringComparison.Ordinal) ||
                !spacingNames.Contains(gap.Value[prefix.Length..]))
            {
                throw new InvalidDataException(
                    $"Gap class '{gap.Type}.{gap.Member}' must use the generated gap prefix and reference a defined spacing size.");
            }
        }

        var sizeValues = manifest.Variables
            .Where(token => token.Type == "SizeVar")
            .Select(token => token.Value)
            .ToHashSet(StringComparer.Ordinal);
        if (!sizeValues.SetEquals(spacingNames))
        {
            throw new InvalidDataException(
                "The SizeVar token values must match the spacingSizes names exactly.");
        }
    }

    private static void ValidateMember(string type, string member, HashSet<string> members)
    {
        ValidateCSharpIdentifier(type, "CSS token type");
        ValidateCSharpIdentifier(member, $"member of '{type}'");
        AddUnique(members, $"{type}.{member}", "C# token member");
    }

    private static void ValidateCSharpIdentifier(string value, string description)
    {
        if (string.IsNullOrWhiteSpace(value) || !CSharpIdentifierRegex().IsMatch(value) ||
            CSharpKeywords.Contains(value))
        {
            throw new InvalidDataException($"Invalid {description} '{value}'.");
        }
    }

    private static void ValidateCssIdentifier(string value, string description)
    {
        if (string.IsNullOrWhiteSpace(value) || !CssIdentifierRegex().IsMatch(value))
        {
            throw new InvalidDataException($"Invalid {description} '{value}'.");
        }
    }

    private static void ValidateCssTokenSuffix(string value, string description)
    {
        if (string.IsNullOrWhiteSpace(value) || !CssTokenSuffixRegex().IsMatch(value))
        {
            throw new InvalidDataException($"Invalid {description} '{value}'.");
        }
    }

    private static void ValidateSassValue(string value, string description)
    {
        if (string.IsNullOrWhiteSpace(value) || !SassValueRegex().IsMatch(value))
        {
            throw new InvalidDataException($"Invalid Sass value '{value}' for {description}.");
        }
    }

    private static void AddUnique(HashSet<string> values, string value, string description)
    {
        if (!values.Add(value))
        {
            throw new InvalidDataException($"Duplicate {description} '{value}'.");
        }
    }

    private static void EnsureUnique(IEnumerable<string> values, string description)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var value in values)
        {
            AddUnique(seen, value, description);
        }
    }

    private static string GenerateCSharp(TokenManifest manifest)
    {
        var output = new StringBuilder("// <auto-generated />\n");
        foreach (var group in manifest.Classes.GroupBy(token => token.Type, StringComparer.Ordinal))
        {
            AppendPartialType(
                output,
                "Beauo.Types.Style.Classes",
                group.Key,
                group.Select(token => (token.Member, $"new({JsonSerializer.Serialize(token.Value)})")));
        }

        foreach (var group in manifest.Variables.GroupBy(token => token.Type, StringComparer.Ordinal))
        {
            AppendPartialType(
                output,
                "Beauo.Types.Style.Variables",
                group.Key,
                group.Select(token =>
                {
                    var arguments = $"{JsonSerializer.Serialize(token.Value)}, {JsonSerializer.Serialize(token.Prefix)}, {JsonSerializer.Serialize(token.ClassName)}";
                    if (token.Accent is not null)
                    {
                        arguments = $"{JsonSerializer.Serialize(token.Value)}, FgColorVar.{token.Accent}, {JsonSerializer.Serialize(token.Prefix)}, {JsonSerializer.Serialize(token.ClassName)}";
                    }

                    return (token.Member, $"new({arguments})");
                }));
        }

        AppendPartialType(
            output,
            "Beauo.Types.Style.Base",
            "CssProperty",
            manifest.Properties.Select(property =>
                (property.Member, $"new({JsonSerializer.Serialize(property.Value)})")));
        return output.ToString();
    }

    private static void AppendPartialType(
        StringBuilder output,
        string namespaceName,
        string typeName,
        IEnumerable<(string Member, string Initializer)> members)
    {
        output.Append("namespace ").Append(namespaceName).AppendLine();
        output.AppendLine("{");
        output.Append("    public sealed partial class ").Append(typeName).AppendLine();
        output.AppendLine("    {");
        foreach (var member in members)
        {
            output.Append("        public static readonly ").Append(typeName).Append(' ')
                .Append(member.Member).Append(" = ").Append(member.Initializer).AppendLine(";");
        }
        output.AppendLine("    }");
        output.AppendLine("}");
    }

    private static string GenerateSass(TokenManifest manifest)
    {
        var output = new StringBuilder("@use \"sass:map\";\n");
        AppendGroupedMap(output, "$classes", manifest.Classes.Select(
                token => (token.Type, token.Member, token.Value))
            .Concat(manifest.Variables.Select(
                token => (token.Type, token.Member, token.ClassName!))));
        AppendGroupedMap(output, "$variables", manifest.Variables.Select(
            token => (token.Type, token.Member, $"--{token.Prefix}-{token.Value}")));
        AppendFlatMap(output, "$properties", manifest.Properties.Select(
            token => (token.Member, token.Value)));
        AppendFlatMap(output, "$variable-prefixes", manifest.Variables
            .GroupBy(token => token.Type, StringComparer.Ordinal)
            .Select(group => (group.Key, group.First().Prefix)));

        AppendFlatMap(output, "$spacing-properties", manifest.Variables
            .Where(token => token.Type == "SizeVar")
            .Select(token => (token.Value, $"--{token.Prefix}-{token.Value}")));

        output.AppendLine("$spacing-sizes: (");
        foreach (var spacing in manifest.SpacingSizes)
        {
            output.Append("  ").Append(QuoteSass(spacing.Name)).Append(": (")
                .Append(spacing.Minimum).Append(", ")
                .Append(spacing.Fluid).Append(", ")
                .Append(spacing.Maximum).AppendLine("),");
        }
        output.AppendLine(");");

        output.AppendLine("$colors: (");
        foreach (var color in manifest.Colors)
        {
            output.Append("  ").Append(QuoteSass(color.Name)).Append(": (")
                .Append(string.Join(", ", color.Rgb)).AppendLine("),");
        }
        output.AppendLine(");");

        AppendFlatMap(output, "$semantic-light", manifest.SemanticColors.Select(
            color => (color.Name, color.Light)));
        AppendFlatMap(output, "$semantic-dark", manifest.SemanticColors.Select(
            color => (color.Name, color.Dark)));
        output.AppendLine("$class-declarations: (");
        foreach (var group in manifest.Classes
                     .Where(token => token.StyleProperty is not null)
                     .GroupBy(token => token.Type, StringComparer.Ordinal))
        {
            output.Append("  ").Append(QuoteSass(group.Key)).AppendLine(": (");
            foreach (var token in group)
            {
                output.Append("    ").Append(QuoteSass(token.Member)).Append(": (")
                    .Append(QuoteSass(token.StyleProperty!)).Append(", ")
                    .Append(QuoteSass(token.StyleValue!)).AppendLine("),");
            }
            output.AppendLine("  ),");
        }
        output.AppendLine(");");

        AppendFlatMap(output, "$utility-prefixes", manifest.UtilityPrefixes.Select(
            prefix => (prefix.Name, prefix.Value)));
        return output.ToString();
    }

    private static void AppendGroupedMap(
        StringBuilder output,
        string mapName,
        IEnumerable<(string Group, string Name, string Value)> items)
    {
        output.Append(mapName).AppendLine(": (");
        foreach (var group in items.GroupBy(item => item.Group, StringComparer.Ordinal))
        {
            output.Append("  ").Append(QuoteSass(group.Key)).AppendLine(": (");
            foreach (var item in group)
            {
                output.Append("    ").Append(QuoteSass(item.Name)).Append(": ")
                    .Append(QuoteSass(item.Value)).AppendLine(",");
            }
            output.AppendLine("  ),");
        }
        output.AppendLine(");");
    }

    private static void AppendFlatMap(
        StringBuilder output,
        string mapName,
        IEnumerable<(string Name, string Value)> items)
    {
        output.Append(mapName).AppendLine(": (");
        foreach (var item in items)
        {
            output.Append("  ").Append(QuoteSass(item.Name)).Append(": ")
                .Append(QuoteSass(item.Value)).AppendLine(",");
        }
        output.AppendLine(");");
    }

    private static string QuoteSass(string value)
        => $"\"{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";

    private static void WriteIfChanged(string path, string content)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        if (File.Exists(fullPath) && File.ReadAllText(fullPath) == content)
        {
            return;
        }

        var temporaryPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
        File.WriteAllText(temporaryPath, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        File.Move(temporaryPath, fullPath, overwrite: true);
    }

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.CultureInvariant)]
    private static partial Regex CSharpIdentifierRegex();

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex CssIdentifierRegex();

    [GeneratedRegex(@"^[A-Za-z0-9_][A-Za-z0-9_-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex CssTokenSuffixRegex();

    [GeneratedRegex(@"^[A-Za-z0-9_ .%()+*/,-]+$", RegexOptions.CultureInvariant)]
    private static partial Regex SassValueRegex();

    private sealed class TokenManifest
    {
        public required List<ClassToken> Classes { get; init; }
        public required List<PropertyToken> Properties { get; init; }
        public required List<VariableToken> Variables { get; init; }
        public required List<SpacingSize> SpacingSizes { get; init; }
        public required List<ColorToken> Colors { get; init; }
        public required List<SemanticColor> SemanticColors { get; init; }
        public required List<UtilityPrefix> UtilityPrefixes { get; init; }
    }

    private sealed record ClassToken(
        string Type,
        string Member,
        string Value,
        string? StyleProperty,
        string? StyleValue);
    private sealed record PropertyToken(string Member, string Value);
    private sealed record VariableToken(
        string Type,
        string Member,
        string Prefix,
        string Value,
        string? ClassName,
        string? Accent);
    private sealed record SpacingSize(string Name, string Minimum, string Fluid, string Maximum);
    private sealed record ColorToken(string Name, int[] Rgb);
    private sealed record SemanticColor(string Name, string Light, string Dark);
    private sealed record UtilityPrefix(string Name, string Value);
}
