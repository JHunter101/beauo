using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Builders;

public sealed class CssClassBuilder
{
    private readonly List<string> _classes = [];
    private readonly HashSet<string> _uniqueClasses = [with(StringComparer.Ordinal)];

    public CssClassBuilder Add(CssClass? cssClass)
    {
        if (cssClass is null)
        {
            return this;
        }

        string className = cssClass.DisplayText;
        if (_uniqueClasses.Add(className))
        {
            _classes.Add(className);
        }

        return this;
    }

    public CssClassBuilder AddIf(bool condition, CssClass? cssClass)
        => condition ? Add(cssClass) : this;

    public override string ToString() => string.Join(" ", _classes);
}