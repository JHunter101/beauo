using System.Text.Json.Serialization;
using Core.Shared.Beauo.Random;

namespace Core.Shared.Beauo.Collections;

public sealed record Deck<T>(
    IReadOnlyList<T> Items,
    IReadOnlyList<T> DiscardPile,
    IReadOnlyList<T> BurnedPile)
{
    [JsonIgnore] public int Count => Items.Count;
    [JsonIgnore] public bool IsEmpty => Items.Count == 0;

    public static Deck<T> Create(IEnumerable<T> items, IRandomSource? shuffleWith = null)
    {
        var list = items.ToList();
        shuffleWith?.Shuffle(list);
        return new Deck<T>(list, [], []);
    }

    public Deck<T> Shuffle(IRandomSource rng)
    {
        var next = Items.ToList();
        rng.Shuffle(next);
        return this with { Items = next };
    }

    public Deck<T> ReshuffleDiscards(IRandomSource rng)
    {
        if (DiscardPile.Count == 0)
        {
            return this;
        }

        var combined = Items.Concat(DiscardPile).ToList();
        rng.Shuffle(combined);
        return this with { Items = combined, DiscardPile = [] };
    }

    public (Deck<T> Deck, T? Item) DrawTop(IRandomSource? reshuffleIfEmpty = null)
    {
        Deck<T> source = Items.Count == 0 && reshuffleIfEmpty is not null
            ? ReshuffleDiscards(reshuffleIfEmpty)
            : this;

        if (source.Items.Count == 0)
        {
            return (source, default);
        }

        var next = source.Items.ToList();
        T? item = next[^1];
        next.RemoveAt(next.Count - 1);
        return (source with { Items = next }, item);
    }

    public (Deck<T> Deck, T? Item) DrawBottom()
    {
        if (Items.Count == 0)
        {
            return (this, default);
        }

        var next = Items.ToList();
        T? item = next[0];
        next.RemoveAt(0);
        return (this with { Items = next }, item);
    }

    public Deck<T> Discard(T item) => this with { DiscardPile = [.. DiscardPile, item] };
    public Deck<T> Burn(T item) => this with { BurnedPile = [.. BurnedPile, item] };
    public Deck<T> PutOnTop(T item) => this with { Items = [.. Items, item] };
    public Deck<T> PutOnBottom(T item) => this with { Items = [item, .. Items] };
    public Deck<T> Return(T item, IRandomSource rng)
    {
        var next = Items.ToList();
        next.Insert(rng.NextInt(0, next.Count + 1), item);
        return this with { Items = next };
    }
}