namespace Core.Shared.Beauo.State;

public sealed record PendingItem<TKey, TItem>(
    Guid InstanceId,
    TKey SourceKey,
    TItem Item);