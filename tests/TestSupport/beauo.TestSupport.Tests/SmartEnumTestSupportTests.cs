using Beauo.Types.Primitives;
using Shouldly;
using Test.Shared;

namespace Beauo.TestSupport.Tests;

[TestClass]
public sealed class SmartEnumTestSupportTests
{
    private sealed class SampleValue : SmartEnum<SampleValue>
    {
        public static readonly SampleValue First = new("first", "First");
        public static readonly SampleValue Second = new("second", "Second");

        private SampleValue(string code, string displayText)
            : base(code, displayText)
        {
        }
    }

    [TestMethod]
    public void VerifyCanProcessAllKnownProcessesEverySmartEnumValue()
    {
        List<SampleValue> processedValues = [];

        SmartEnumTestSupport.VerifyCanProcessAllKnown<SampleValue>(processedValues.Add);

        CollectionAssert.AreEquivalent(new[] { SampleValue.First, SampleValue.Second }, processedValues);
    }

    [TestMethod]
    public void VerifyInvalidCodeThrowsRequiresActionToRejectCode()
    {
        SmartEnumTestSupport.VerifyInvalidCodeThrows<SampleValue>(SampleValue.FromCode);

        Should.Throw<ShouldAssertException>(() =>
            SmartEnumTestSupport.VerifyInvalidCodeThrows<SampleValue>(_ => SampleValue.First));
    }
}