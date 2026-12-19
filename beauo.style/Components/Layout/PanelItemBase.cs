using Microsoft.AspNetCore.Components;

namespace Beauo.Components.Layout;

public abstract class PanelItemBase : ComponentBase, IDisposable
{
    [CascadingParameter] internal PanelGroup? Group { get; set; }
    [Parameter, EditorRequired] public RenderFragment Header { get; set; } = default!;
    [Parameter] public bool Bordered { get; set; } = true;

    private PanelGroup? _registeredGroup;
    internal string ItemId { get; } = $"beauo-panel-{Guid.NewGuid():N}";

    protected override void OnParametersSet()
    {
        ArgumentNullException.ThrowIfNull(Header);
        if (_registeredGroup != Group)
        {
            _registeredGroup?.Unregister(this);
            _registeredGroup = Group;
            _registeredGroup?.Register(this);
        }
    }

    protected string PanelClass => Group is null && Bordered ? "panel bordered" : "panel";

    public void Dispose()
    {
        _registeredGroup?.Unregister(this);
        GC.SuppressFinalize(this);
    }
}