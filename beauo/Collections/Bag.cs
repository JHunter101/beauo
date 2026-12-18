using System.Text.Json.Serialization;
using Core.Shared.Beauo.Random;

namespace Core.Shared.Beauo.Collections;

public sealed record Bag<T>(
    IReadOnlyList<T> Items,
    IReadOnlyList<T> DiscardPile,
    IReadOnlyList<T> BurnedPile)
{
    [JsonIgnore] public int Count => Items.Count;
    [JsonIgnore] public bool IsEmpty => Items.Count == 0;

    public static Bag<T> Create(IEnumerable<T> items)
        => new([.. items], [], []);

    public Bag<T> Refill()
        => DiscardPile.Count == 0
            ? this
            : this with { Items = [.. Items, .. DiscardPile], DiscardPile = [] };

    public (Bag<T> Bag, T? Item) Draw(IRandomSource rng, bool refillIfEmpty = false)
    {
        Bag<T> source = Items.Count == 0 && refillIfEmpty ? Refill() : this;
        if (source.Items.Count == 0)
        {
            return (source, default);
        }

        int index = rng.NextInt(0, source.Items.Count);
        var next = source.Items.ToList();
        T? item = next[index];
        next.RemoveAt(index);
        return (source with { Items = next }, item);
    }

    public Bag<T> Discard(T item) => this with { DiscardPile = [.. DiscardPile, item] };
    public Bag<T> Burn(T item) => this with { BurnedPile = [.. BurnedPile, item] };
    public Bag<T> Return(T item) => this with { Items = [.. Items, item] };
}