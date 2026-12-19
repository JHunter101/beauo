namespace Beauo.Services.State;

public abstract class ObservableStore<TState>(TState initialState) : IStateNotifier, IActionSource
    where TState : notnull
{
    private readonly Stack<TState> _undo = new();
    private readonly List<LogEntry> _log = [];

    public TState State { get; private set; } = initialState;
    public IReadOnlyList<LogEntry> Log => _log.AsReadOnly();
    public bool CanUndo => _undo.Count > 0;

    public event Action? Changed;

    public event Action<LogEntry>? ActionReported;

    public bool Undo()
    {
        if (_undo.Count == 0)
        {
            return false;
        }

        State = _undo.Pop();
        var entry = new LogEntry(DateTimeOffset.UtcNow, "Undo", "Reverted last action.", IsUndo: true);
        _log.Add(entry);
        NotifyAction(entry);
        return true;
    }

    public PersistedStorePayload<TState> ExportSnapshot()
        => new(State, [.. _log], _undo.Reverse().ToList());

    public void ImportSnapshot(PersistedStorePayload<TState> payload)
    {
        _undo.Clear();
        foreach (TState entry in payload.UndoHistory)
        {
            _undo.Push(entry);
        }

        _log.Clear();
        _log.AddRange(payload.Log);
        State = payload.State;
        Changed?.Invoke();
    }

    protected void Commit(Func<TState, TState> transition, string action, string summary)
    {
        TState previous = State;
        TState next = transition(previous);
        if (EqualityComparer<TState>.Default.Equals(previous, next))
        {
            return;
        }

        _undo.Push(previous);
        State = next;
        var entry = new LogEntry(DateTimeOffset.UtcNow, action, summary);
        _log.Add(entry);
        NotifyAction(entry);
    }

    protected void Reset(TState next, string action, string summary, bool clearLog = true)
    {
        _undo.Clear();
        if (clearLog)
        {
            _log.Clear();
        }

        State = next;
        var entry = new LogEntry(DateTimeOffset.UtcNow, action, summary);
        _log.Add(entry);
        NotifyAction(entry);
    }

    private void NotifyAction(LogEntry entry)
    {
        try
        {
            ActionReported?.Invoke(entry);
        }
        finally
        {
            Changed?.Invoke();
        }
    }
}