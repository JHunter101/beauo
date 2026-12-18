namespace Core.Shared.Beauo.Primitives;

public sealed class CodeRegistry<T> where T : class, ICodeDisplayable
{
    private readonly Dictionary<string, T> _items;

    public CodeRegistry(IEnumerable<T> items)
    {
        _items = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
        foreach (T item in items)
        {
            if (!_items.TryAdd(item.Code, item))
            {
                throw new InvalidOperationException(
                    $"Duplicate {typeof(T).Name} code '{item.Code}'.");
            }
        }
    }

    public IReadOnlyCollection<T> All => _items.Values;

    public bool Contains(string? code)
        => !string.IsNullOrWhiteSpace(code) && _items.ContainsKey(code.Trim());

    public bool TryGet(string? code, out T item)
    {
        if (!string.IsNullOrWhiteSpace(code) && _items.TryGetValue(code.Trim(), out T? match))
        {
            item = match;
            return true;
        }

        item = null!;
        return false;
    }

    public T Get(string code)
        => TryGet(code, out T? item)
            ? item
            : throw new KeyNotFoundException($"Unknown {typeof(T).Name} code '{code}'.");
}