using Beauo.Types.Primitives;
using Shouldly;

namespace Test.Shared;

public static class SmartEnumTestSupport
{
    public static void VerifyCanProcessAllKnown<TSmartEnum>(Action<TSmartEnum> action)
        where TSmartEnum : SmartEnum<TSmartEnum>
    {
        foreach (TSmartEnum value in SmartEnum<TSmartEnum>.All)
        {
            Should.NotThrow(() => action(value), $"Action should accept '{value.Code}'.");
        }
    }

    public static void VerifyInvalidCodeThrows<TSmartEnum>(Func<string, TSmartEnum> fromCode)
        where TSmartEnum : SmartEnum<TSmartEnum>
    {
        string invalidCode = $"__invalid_{Guid.NewGuid():N}__";
        SmartEnum<TSmartEnum>.TryFromCode(invalidCode, out _)
            .ShouldBeFalse($"Generated code '{invalidCode}' must not be a known code.");

        Should.Throw<ArgumentException>(() => fromCode(invalidCode), $"Code '{invalidCode}' should be rejected.");
    }
}