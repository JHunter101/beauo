using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed partial class SizeVar : CssVariable
{
    private SizeVar(string type, string prefix, string className) : base(type, prefix, className)
    {
    }
}