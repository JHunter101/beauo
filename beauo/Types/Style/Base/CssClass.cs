namespace Beauo.Types.Style.Base;

public abstract class CssClass
{
    internal CssClass(string displayText)
    {
        DisplayText = displayText;
    }

    public string DisplayText { get; }

    public override string ToString() => DisplayText;
}

internal sealed class CssVariableClass(string displayText) : CssClass(displayText)
{
}
