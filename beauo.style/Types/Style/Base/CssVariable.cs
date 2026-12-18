namespace Beauo.Types.Style.Base;

public abstract class CssVariable
{
    protected CssVariable(string value, string prefix, string className)
    {
        DisplayText = value;
        AsValue = $"var(--{prefix}-{value})";
        AsClass = new CssVariableClass(className);
    }

    public string DisplayText { get; }
    public string AsValue { get; }
    public CssClass AsClass { get; }

    public override string ToString() => DisplayText;
}