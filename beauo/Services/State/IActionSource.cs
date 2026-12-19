namespace Beauo.Services.State;

public interface IActionSource
{
    event Action<LogEntry>? ActionReported;
}