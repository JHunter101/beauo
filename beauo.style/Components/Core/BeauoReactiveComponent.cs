using Beauo.Services.State;
using Microsoft.AspNetCore.Components;

namespace Beauo.Components.Core;

public abstract class BeauoReactiveComponent : ComponentBase, IDisposable
{
    private readonly List<IStateNotifier> _subscriptions = [];
    private bool _disposed;

    protected void Subscribe(IStateNotifier notifier)
    {
        if (_subscriptions.Contains(notifier))
        {
            return;
        }

        notifier.Changed += OnSourceChanged;
        _subscriptions.Add(notifier);
    }

    private void OnSourceChanged()
    {
        if (_disposed)
        {
            return;
        }

        _ = InvokeAsync(StateHasChanged);
    }

    public virtual void Dispose()
    {
        _disposed = true;
        foreach (IStateNotifier notifier in _subscriptions)
        {
            notifier.Changed -= OnSourceChanged;
        }

        _subscriptions.Clear();
        GC.SuppressFinalize(this);
    }
}