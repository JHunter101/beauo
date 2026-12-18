namespace Beauo.Types.Style.Base;

public sealed partial class CssProperty
{
    private CssProperty(string displayText)
    {
        DisplayText = displayText;
    }

    public string DisplayText { get; }

    public override string ToString() => DisplayText;
}
