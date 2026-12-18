namespace Beauo.Types.Style.Base;

public sealed class CssValue
{
    private CssValue(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static CssValue FromExpression(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (value.IndexOfAny([';', '{', '}']) >= 0 || value.Any(char.IsControl))
        {
            throw new ArgumentException("A CSS value cannot contain declaration separators or control characters.", nameof(value));
        }

        return new CssValue(value);
    }

    public override string ToString() => Value;
}
