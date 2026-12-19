namespace Beauo.Services.State;

public sealed record LogEntry(
    DateTimeOffset Timestamp,
    string Action,
    string Summary,
    bool IsUndo = false);