using Beauo.Services.State;

namespace Beauo.Components.Feedback;

public sealed class ToastService : IStateNotifier
{
    private readonly List<ToastNotification> _notifications = [];

    public event Action? Changed;

    public IReadOnlyList<ToastNotification> Notifications => _notifications.AsReadOnly();

    public Guid Show(string message, ToastSeverity severity = ToastSeverity.Information, TimeSpan? duration = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        if (!Enum.IsDefined(severity))
        {
            throw new ArgumentOutOfRangeException(nameof(severity));
        }

        if (duration is { } value && (value <= TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue))
        {
            throw new ArgumentOutOfRangeException(nameof(duration));
        }

        var notification = new ToastNotification(Guid.NewGuid(), message, severity, duration);
        _notifications.Add(notification);
        Changed?.Invoke();
        return notification.Id;
    }

    public bool Dismiss(Guid id)
    {
        int index = _notifications.FindIndex(notification => notification.Id == id);
        if (index < 0)
        {
            return false;
        }

        _notifications.RemoveAt(index);
        Changed?.Invoke();
        return true;
    }

    public void Clear()
    {
        if (_notifications.Count == 0)
        {
            return;
        }

        _notifications.Clear();
        Changed?.Invoke();
    }
}