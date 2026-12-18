using Beauo.Random;

namespace Core.Shared.Beauo.Random;

public sealed class SeededRandom : IRandomSource
{
    private readonly System.Random _random;

    public SeededRandom(int? seed = null)
    {
        Seed = seed ?? System.Random.Shared.Next();
        _random = new System.Random(Seed);
    }

    public int Seed { get; }

    public int NextInt(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);

    public double NextDouble() => _random.NextDouble();
}