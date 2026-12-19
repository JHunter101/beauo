using Beauo.Services.Random;

namespace beauo.Tests;

[TestClass]
public sealed class SeededRandomTests
{
    [TestMethod]
    public void SameSeedProducesSameSequence()
    {
        var first = new SeededRandom(42);
        var second = new SeededRandom(42);
        int[] firstValues = Enumerable.Range(0, 5).Select(_ => first.NextInt(0, 100)).ToArray();
        int[] secondValues = Enumerable.Range(0, 5).Select(_ => second.NextInt(0, 100)).ToArray();

        CollectionAssert.AreEqual(firstValues, secondValues);
    }
}