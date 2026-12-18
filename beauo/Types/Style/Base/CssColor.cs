namespace Beauo.Types.Style.Base;

public abstract class CssColor(string name, string prefix, string className) : CssVariable(name, prefix, className)
{
    public string AsRgbValue(int a = 1) => $"rgba({AsValue}, {a})";
}