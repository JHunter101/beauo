using Beauo.Types.Style.Classes;

namespace Beauo.Components;

internal static class TypographyAttributes
{
    public static string ClassNames(TextAlignClass align, IReadOnlyDictionary<string, object>? attributes)
    {
        string? additionalClass = attributes?
            .FirstOrDefault(attribute => string.Equals(attribute.Key, "class", StringComparison.OrdinalIgnoreCase))
            .Value?.ToString();

        return string.IsNullOrWhiteSpace(additionalClass) ? align.ToString() : $"{align} {additionalClass}";
    }
}
