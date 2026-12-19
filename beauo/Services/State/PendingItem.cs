namespace Beauo.Services.State;

public sealed record PendingItem<TKey, TItem>(
    Guid InstanceId,
    TKey SourceKey,
    TItem Item);