namespace Core.Shared.Beauo.Random;

public static class RandomSourceExtensions
{
    public static void Shuffle<T>(this IRandomSource rng, IList<T> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = rng.NextInt(0, i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static T PickOne<T>(this IRandomSource rng, IReadOnlyList<T> items)
    {
        return items.Count == 0
            ? throw new InvalidOperationException("Cannot pick from an empty collection.")
            : items[rng.NextInt(0, items.Count)];
    }
}