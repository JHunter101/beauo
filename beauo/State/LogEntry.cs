namespace Core.Shared.Beauo.State;

public sealed record LogEntry(
    DateTimeOffset Timestamp,
    string Action,
    string Summary,
    bool IsUndo = false);