namespace Beauo.Services.State;

public sealed class SessionActionLog : IStateNotifier, IDisposable
{
    private const int Capacity = 10_000;
    private readonly object _gate = new();
    private readonly Queue<LogEntry> _entries = new();
    private readonly Dictionary<IActionSource, Action<LogEntry>> _sources = [with(ReferenceEqualityComparer.Instance)];
    private bool _disposed;

    public event Action? Changed;

    public IReadOnlyList<LogEntry> Entries
    {
        get
        {
            lock (_gate)
            {
                return Array.AsReadOnly(_entries.ToArray());
            }
        }
    }

    public bool Connect(IActionSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_sources.ContainsKey(source))
            {
                return false;
            }

            void handler(LogEntry entry) => Capture(source, handler!, entry);
            _sources.Add(source, handler);
            source.ActionReported += handler;
            return true;
        }
    }

    public bool Disconnect(IActionSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (!_sources.Remove(source, out Action<LogEntry>? handler))
            {
                return false;
            }

            source.ActionReported -= handler;
            return true;
        }
    }

    public void Clear()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_entries.Count == 0)
            {
                return;
            }

            _entries.Clear();
        }

        Changed?.Invoke();
    }

    private void Capture(IActionSource source, Action<LogEntry> handler, LogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        lock (_gate)
        {
            if (_disposed || !_sources.TryGetValue(source, out Action<LogEntry>? current) || current != handler)
            {
                return;
            }

            if (_entries.Count == Capacity)
            {
                _entries.Dequeue();
            }

            _entries.Enqueue(entry);
        }

        Changed?.Invoke();
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            foreach ((IActionSource? source, Action<LogEntry>? handler) in _sources)
            {
                source.ActionReported -= handler;
            }

            _sources.Clear();
        }

        GC.SuppressFinalize(this);
    }
}