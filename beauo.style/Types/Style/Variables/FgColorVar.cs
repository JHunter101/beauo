using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed partial class FgColorVar : CssColor
{
    public string AsRGBA(int a = 1) => $"rgba({AsValue}, {a})";

    private FgColorVar(string type, string prefix, string className) : base(type, prefix, className)
    {
    }
}