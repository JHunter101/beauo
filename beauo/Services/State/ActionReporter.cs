namespace Beauo.Services.State;

public sealed class ActionReporter : IActionSource
{
    public event Action<LogEntry>? ActionReported;

    public void Report(string action, string summary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(summary);
        ActionReported?.Invoke(new LogEntry(DateTimeOffset.UtcNow, action, summary));
    }
}