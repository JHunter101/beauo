using Shouldly;
using Test.Shared;

namespace Beauo.TestSupport.Tests;

[TestClass]
public sealed class BehaviorTestSupportTests
{
    [TestMethod]
    public void VerifyCanProcessAllProcessesEveryInput()
    {
        int[] inputs = [1, 2, 3];
        List<int> processedInputs = [];

        BehaviorTestSupport.VerifyCanProcessAll(inputs, processedInputs.Add);

        CollectionAssert.AreEqual(inputs, processedInputs);
    }

    [TestMethod]
    public void VerifyCanProcessAllFailureIncludesInputAndCause()
    {
        ShouldAssertException exception = Should.Throw<ShouldAssertException>(() =>
            BehaviorTestSupport.VerifyCanProcessAll(["bad input"], _ =>
                throw new InvalidOperationException("bad action")));

        exception.Message.ShouldContain("bad input");
        exception.Message.ShouldContain("bad action");
    }

    [TestMethod]
    public void VerifyResultsMatchAcceptsEachExpectedResult()
    {
        (int Input, int Expected)[] cases = [(1, 2), (3, 6)];

        BehaviorTestSupport.VerifyResultsMatch(cases, input => input * 2);
    }

    [TestMethod]
    public void VerifyResultsMatchFailureIncludesInputExpectedAndActual()
    {
        ShouldAssertException exception = Should.Throw<ShouldAssertException>(() =>
            BehaviorTestSupport.VerifyResultsMatch([(Input: "move", Expected: "accepted")], _ => "rejected"));

        exception.Message.ShouldContain("move");
        exception.Message.ShouldContain("accepted");
        exception.Message.ShouldContain("rejected");
    }

    [TestMethod]
    public void VerifyInvalidValuesThrowChecksEveryInput()
    {
        int[] inputs = [0, -1];
        List<int> rejectedInputs = [];

        BehaviorTestSupport.VerifyInvalidValuesThrow<int, ArgumentOutOfRangeException>(
            inputs,
            input =>
            {
                rejectedInputs.Add(input);
                throw new ArgumentOutOfRangeException(nameof(input));
            });

        CollectionAssert.AreEqual(inputs, rejectedInputs);
    }

    [TestMethod]
    public void VerifyInvalidValuesThrowFailureIncludesInputAndExceptionTypes()
    {
        ShouldAssertException exception = Should.Throw<ShouldAssertException>(() =>
            BehaviorTestSupport.VerifyInvalidValuesThrow<string, ArgumentOutOfRangeException>(
                ["invalid move"],
                _ => throw new InvalidOperationException("unexpected failure")));

        exception.Message.ShouldContain("invalid move");
        exception.Message.ShouldContain(nameof(ArgumentOutOfRangeException));
        exception.Message.ShouldContain(nameof(InvalidOperationException));
    }

    [TestMethod]
    public void EmptyInputsPerformNoChecks()
    {
        BehaviorTestSupport.VerifyCanProcessAll(Array.Empty<int>(), _ => Assert.Fail("Action should not run."));
        BehaviorTestSupport.VerifyResultsMatch(
            Array.Empty<(int Input, int Expected)>(),
            _ => throw new InvalidOperationException("Function should not run."));
        BehaviorTestSupport.VerifyInvalidValuesThrow<int, ArgumentOutOfRangeException>(
            Array.Empty<int>(),
            _ => Assert.Fail("Action should not run."));
    }

    [TestMethod]
    public void NullArgumentsAreRejected()
    {
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyCanProcessAll<int>(null!, _ => { }));
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyCanProcessAll(Array.Empty<int>(), null!));
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyResultsMatch<int, int>(null!, _ => 0));
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyResultsMatch(Array.Empty<(int Input, int Expected)>(), null!));
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyInvalidValuesThrow<int, ArgumentOutOfRangeException>(null!, _ => { }));
        Should.Throw<ArgumentNullException>(() =>
            BehaviorTestSupport.VerifyInvalidValuesThrow<int, ArgumentOutOfRangeException>(
                Array.Empty<int>(),
                null!));
    }
}