using Shouldly;

namespace Test.Shared;

public static class BehaviorTestSupport
{
    public static void VerifyCanProcessAll<TInput>(IEnumerable<TInput> inputs, Action<TInput> action)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(action);

        foreach (TInput input in inputs)
        {
            Should.NotThrow(() => action(input), $"Action should accept input '{input}'.");
        }
    }

    public static void VerifyResultsMatch<TInput, TExpected>(
        IEnumerable<(TInput Input, TExpected Expected)> cases,
        Func<TInput, TExpected> action)
    {
        ArgumentNullException.ThrowIfNull(cases);
        ArgumentNullException.ThrowIfNull(action);

        foreach ((TInput input, TExpected expected) in cases)
        {
            TExpected actual = action(input);
            actual.ShouldBe(expected, $"Input: '{input}'.");
        }
    }

    public static void VerifyInvalidValuesThrow<TInput, TException>(
        IEnumerable<TInput> inputs,
        Action<TInput> action)
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(action);

        foreach (TInput input in inputs)
        {
            Should.Throw<TException>(() => action(input), $"Action should reject input '{input}'.");
        }
    }
}