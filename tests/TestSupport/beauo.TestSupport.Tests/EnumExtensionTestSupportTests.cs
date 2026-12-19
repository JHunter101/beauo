using Shouldly;
using Test.Shared;

namespace Beauo.TestSupport.Tests;

[TestClass]
public sealed class EnumExtensionTestSupportTests
{
    private enum SampleValue
    {
        First,
        Second
    }

    [TestMethod]
    public void VerifyCanProcessAllKnownProcessesEveryEnumValue()
    {
        List<SampleValue> processedValues = [];

        EnumExtensionTestSupport.VerifyCanProcessAllKnown<SampleValue>(processedValues.Add);

        CollectionAssert.AreEqual(new[] { SampleValue.First, SampleValue.Second }, processedValues);
    }

    [TestMethod]
    public void VerifyInvalidValueThrowsRequiresActionToRejectValue()
    {
        static void RejectUndefinedValue(SampleValue value)
        {
            if (!Enum.IsDefined(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
        }

        EnumExtensionTestSupport.VerifyInvalidValueThrows<SampleValue>(RejectUndefinedValue);

        Should.Throw<ShouldAssertException>(() =>
            EnumExtensionTestSupport.VerifyInvalidValueThrows<SampleValue>(_ => { }));
    }
}