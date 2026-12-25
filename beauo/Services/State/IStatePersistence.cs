namespace Beauo.Services.State;

public sealed record PersistedStorePayload<TState>(
    TState State,
    IReadOnlyList<LogEntry> Log,
    IReadOnlyList<TState> UndoHistory);

public interface IStatePersistence<TState>
{
    Task SaveAsync(string key, PersistedStorePayload<TState> payload, CancellationToken ct = default);

    Task<PersistedStorePayload<TState>?> LoadAsync(string key, CancellationToken ct = default);

    Task ClearAsync(string key, CancellationToken ct = default);
}