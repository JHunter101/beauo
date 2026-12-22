using Microsoft.AspNetCore.Components;

namespace Beauo.Components.Feedback;

public abstract class OverlayService
{
    private readonly List<OverlayInstance> _instances = [];

    internal event Action? Changed;
    internal IReadOnlyList<OverlayInstance> Instances => _instances.ToArray();

    public void Show<TComponent>(IDictionary<string, object>? parameters = null) where TComponent : IComponent
    {
        _instances.Add(new OverlayInstance(this, typeof(TComponent), parameters is null ? null : new Dictionary<string, object>(parameters)));
        Changed?.Invoke();
    }

    public void Close()
    {
        OverlayInstance? instance = _instances.LastOrDefault(item => item.IsOpen);
        if (instance is not null)
            Close(instance);
    }

    internal void Close(OverlayInstance instance)
    {
        if (instance.IsOpen && _instances.Contains(instance))
        {
            instance.IsOpen = false;
            Changed?.Invoke();
        }
    }

    internal void CompleteClose(OverlayInstance instance)
    {
        if (_instances.Remove(instance))
            Changed?.Invoke();
    }
}

internal sealed class OverlayInstance(OverlayService service, Type componentType, IDictionary<string, object>? parameters)
{
    public Type ComponentType { get; } = componentType;
    public IDictionary<string, object>? Parameters { get; } = parameters;
    public bool IsOpen { get; set; } = true;
    public void Close() => service.Close(this);
    public void CompleteClose() => service.CompleteClose(this);
}

internal sealed class OverlayContext(OverlayInstance instance)
{
    public bool IsOpen { get; } = instance.IsOpen;
    public void Close() => instance.Close();
    public void CompleteClose() => instance.CompleteClose();
}
