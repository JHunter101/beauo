namespace Core.Shared.Beauo.State;

public abstract class ObservableStore<TState>(TState initialState)
    where TState : notnull
{
    private readonly Stack<TState> _undo = new();
    private readonly List<LogEntry> _log = [];

    public TState State { get; private set; } = initialState;
    public IReadOnlyList<LogEntry> Log => _log.AsReadOnly();
    public bool CanUndo => _undo.Count > 0;

    public event Action? Changed;

    public bool Undo()
    {
        if (_undo.Count == 0)
        {
            return false;
        }

        State = _undo.Pop();
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, "Undo", "Reverted last action.", IsUndo: true));
        Changed?.Invoke();
        return true;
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
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, action, summary));
        Changed?.Invoke();
    }

    protected void Reset(TState next, string action, string summary, bool clearLog = true)
    {
        _undo.Clear();
        if (clearLog)
        {
            _log.Clear();
        }

        State = next;
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, action, summary));
        Changed?.Invoke();
    }
}