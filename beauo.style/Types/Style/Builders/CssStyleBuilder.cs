using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Builders;

public sealed class CssStyleBuilder
{
    private readonly Dictionary<string, string> _styles = [with(StringComparer.Ordinal)];

    public CssStyleBuilder AddStyle(CssProperty property, CssValue? value)
    {
        if (value is null)
        {
            _styles.Remove(property.DisplayText);
        }
        else
        {
            _styles[property.DisplayText] = value.Value;
        }

        return this;
    }

    public override string ToString()
        => string.Join(" ", _styles.Select(style => $"{style.Key}: {style.Value};"));
}