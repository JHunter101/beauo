using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed partial class BgColorVar : CssColor
{
    public FgColorVar Accent { get; }

    private BgColorVar(string type, FgColorVar accent, string prefix, string className) : base(type, prefix, className)
        => Accent = accent;
}