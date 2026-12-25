using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Web.Client.Components.Documentation;

internal static class ComponentExampleSource
{
    private static readonly Lazy<IReadOnlyDictionary<string, string>> EmbeddedMarkup = new(LoadEmbeddedMarkup);
    private static readonly Regex IdAttribute = new("(?:^|\\s)Id\\s*=\\s*\"(?<id>[^\"]*)\"", RegexOptions.CultureInvariant);

    internal static string GetMarkup(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        if (!EmbeddedMarkup.Value.TryGetValue(id, out string? markup))
        {
            throw new InvalidOperationException($"No component example with Id '{id}' was found in the embedded Razor pages.");
        }

        return markup;
    }

    internal static string GetMarkup(IEnumerable<string> pageSources, string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        IReadOnlyDictionary<string, string> examples = CreateMarkupLookup(pageSources);
        if (!examples.TryGetValue(id, out string? markup))
        {
            throw new InvalidOperationException($"No component example with Id '{id}' was found in the supplied Razor pages.");
        }

        return markup;
    }

    internal static string ExtractMarkup(string pageSource, string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        string[] matches = ReadExamples(pageSource)
            .Where(example => string.Equals(example.Id, id, StringComparison.Ordinal))
            .Select(example => NormalizeMarkup(example.Markup))
            .ToArray();

        return matches.Length switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"No component example with Id '{id}' was found in the Razor page."),
            _ => throw new InvalidOperationException($"More than one component example with Id '{id}' was found in the Razor page.")
        };
    }

    private static IReadOnlyDictionary<string, string> LoadEmbeddedMarkup()
    {
        Assembly assembly = typeof(ComponentExampleSource).Assembly;
        IEnumerable<string> pageSources = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".Pages.", StringComparison.Ordinal)
                && name.EndsWith(".razor", StringComparison.Ordinal))
            .Select(name =>
            {
                using Stream stream = assembly.GetManifestResourceStream(name)
                    ?? throw new InvalidOperationException($"Embedded component page '{name}' could not be opened.");
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd();
            });

        return CreateMarkupLookup(pageSources);
    }

    private static IReadOnlyDictionary<string, string> CreateMarkupLookup(IEnumerable<string> pageSources)
    {
        var examples = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string source in pageSources)
        {
            foreach ((string id, string markup) in ReadExamples(source)
                         .Select(example => (example.Id, NormalizeMarkup(example.Markup))))
            {
                if (!examples.TryAdd(id, markup))
                {
                    throw new InvalidOperationException($"More than one component example with Id '{id}' was found in the Razor pages.");
                }
            }
        }

        return examples;
    }

    private static IEnumerable<(string Id, string Markup)> ReadExamples(string source)
    {
        const string componentTag = "<ComponentExample";
        const string closingTag = "</ComponentExample>";
        int position = 0;

        while (TryFindTag(source, componentTag, ref position, out int openingStart, out int openingEnd))
        {
            Match idMatch = IdAttribute.Match(source[openingStart..(openingEnd + 1)]);
            if (!idMatch.Success)
            {
                throw new InvalidOperationException("Each component example must declare a literal Id attribute.");
            }

            string id = idMatch.Groups["id"].Value;
            if (id.Contains('@') || id.Contains('{') || id.Contains('}'))
            {
                throw new InvalidOperationException($"Component example Id '{id}' is dynamic; each ComponentExample must use a literal Id.");
            }

            int bodyStart = openingEnd + 1;
            int bodyEnd = FindMatchingClosingTag(source, bodyStart, componentTag, closingTag);
            if (bodyEnd < 0)
            {
                throw new InvalidOperationException($"The component example with Id '{id}' has no closing tag.");
            }

            yield return (id, source[bodyStart..bodyEnd]);
            position = bodyEnd + closingTag.Length;
        }
    }

    private static int FindMatchingClosingTag(string source, int position, string openingTag, string closingTag)
    {
        int depth = 1;
        while (depth > 0)
        {
            int nextOpening = FindTagStart(source, openingTag, position);
            int nextClosing = FindTagStart(source, closingTag, position);
            if (nextClosing < 0)
            {
                return -1;
            }

            if (nextOpening >= 0 && nextOpening < nextClosing)
            {
                int nestedEnd = FindTagEnd(source, nextOpening);
                if (nestedEnd < 0)
                {
                    return -1;
                }

                if (source[nestedEnd - 1] != '/')
                {
                    depth++;
                }

                position = nestedEnd + 1;
                continue;
            }

            depth--;
            if (depth == 0)
            {
                return nextClosing;
            }

            int closingEnd = FindTagEnd(source, nextClosing);
            if (closingEnd < 0)
            {
                return -1;
            }

            position = closingEnd + 1;
        }

        return -1;
    }

    private static bool TryFindTag(string source, string tag, ref int position, out int tagStart, out int tagEnd)
    {
        tagStart = FindTagStart(source, tag, position);
        if (tagStart < 0)
        {
            tagEnd = -1;
            return false;
        }

        tagEnd = FindTagEnd(source, tagStart);
        if (tagEnd < 0)
        {
            throw new InvalidOperationException($"The Razor source contains an unterminated '{tag}' tag.");
        }

        position = tagEnd + 1;
        return true;
    }

    private static int FindTagStart(string source, string tag, int position)
    {
        while ((position = source.IndexOf(tag, position, StringComparison.Ordinal)) >= 0)
        {
            int nameEnd = position + tag.Length;
            if (tag.EndsWith('>') || nameEnd == source.Length || char.IsWhiteSpace(source[nameEnd]) || source[nameEnd] is '>' or '/')
            {
                return position;
            }

            position = nameEnd;
        }

        return -1;
    }

    private static int FindTagEnd(string source, int tagStart)
    {
        char quote = '\0';
        for (int index = tagStart; index < source.Length; index++)
        {
            char current = source[index];
            if (quote != '\0')
            {
                if (current == quote)
                {
                    quote = '\0';
                }
            }
            else if (current is '\'' or '"')
            {
                quote = current;
            }
            else if (current == '>')
            {
                return index;
            }
        }

        return -1;
    }

    private static string NormalizeMarkup(string markup)
    {
        string[] lines = markup.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n');

        int first = 0;
        int last = lines.Length - 1;
        while (first <= last && string.IsNullOrWhiteSpace(lines[first]))
        {
            first++;
        }

        while (last >= first && string.IsNullOrWhiteSpace(lines[last]))
        {
            last--;
        }

        if (first > last)
        {
            return string.Empty;
        }

        int indentation = lines[first..(last + 1)]
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Min(CountLeadingWhitespace);

        var normalized = new StringBuilder();
        for (int index = first; index <= last; index++)
        {
            if (index > first)
            {
                normalized.Append('\n');
            }

            string line = lines[index];
            normalized.Append(line.AsSpan(Math.Min(indentation, CountLeadingWhitespace(line))));
        }

        return normalized.ToString();
    }

    private static int CountLeadingWhitespace(string line)
    {
        int count = 0;
        while (count < line.Length && char.IsWhiteSpace(line[count]))
        {
            count++;
        }

        return count;
    }
}
