using System.Globalization;
using Beauo.Components.Animation;
using Beauo.Components.Animations;
using Bunit;
using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class AnimationWrapperTests
{
    [TestMethod]
    public async Task CompletionWaitsForBrowserInsteadOfElapsedDuration()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/animation.js");
        module.Mode = JSRuntimeMode.Loose;
        JSRuntimeInvocationHandler<string> observation = module.Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<FlipWrapper> component = context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.Zero)
            .Add(x => x.OnAnimationComplete, () => completed.TrySetResult()));

        await Task.Delay(350);
        Assert.IsTrue(component.Find("div").ClassList.Contains("active"));
        Assert.IsFalse(completed.Task.IsCompleted);
        observation.SetResult("completed");
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(2));
        component.WaitForAssertion(() => Assert.IsFalse(component.Find("div").ClassList.Contains("active")));
    }

    [TestMethod]
    public void CancelledAnimationSettlesWithoutCompletionCallback()
    {
        using var context = new BunitContext();
        JSRuntimeInvocationHandler<string> observation = SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        int completions = 0;
        IRenderedComponent<ShakeWrapper> component = context.Render<ShakeWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.OnAnimationComplete, () => completions++));

        observation.SetResult("cancelled");
        component.WaitForAssertion(() => Assert.IsFalse(component.Find("div").ClassList.Contains("active")));
        Assert.AreEqual(0, completions);
    }

    [TestMethod]
    public async Task FlipIgnoresTriggersReceivedDuringAnimation() => await VerifyBusyTriggerIsIgnored<FlipWrapper>();

    [TestMethod]
    public async Task ShakeIgnoresTriggersReceivedDuringAnimation() => await VerifyBusyTriggerIsIgnored<ShakeWrapper>();

    [TestMethod]
    public async Task NewTriggerAfterCompletionStartsAnotherAnimation()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = SetupAnimation(context);
        JSRuntimeInvocationHandler<string> observation = module.Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        int completions = 0;
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<FlipWrapper> component = context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(20))
            .Add(x => x.OnAnimationComplete, () =>
            {
                if (++completions == 1)
                {
                    first.TrySetResult();
                }
                else
                {
                    second.TrySetResult();
                }
            }));

        observation.SetResult("completed");
        await first.Task.WaitAsync(TimeSpan.FromSeconds(3));
        JSRuntimeInvocationHandler<string> next = module.Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        component.Render(parameters => parameters.Add(x => x.AnimationToken, 2));
        Assert.IsTrue(component.Find("div").ClassList.Contains("active"));
        next.SetResult("completed");
        await second.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Assert.AreEqual(2, completions);
    }

    [TestMethod]
    public void AnimationTimingsUseCssCompatibleNumbers()
    {
        CultureInfo previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            using var context = new BunitContext();
            IRenderedComponent<FlipWrapper> component = context.Render<FlipWrapper>(parameters => parameters
                .Add(x => x.Duration, TimeSpan.FromMilliseconds(12.5))
                .Add(x => x.Stagger, TimeSpan.FromMilliseconds(2.5))
                .Add(x => x.Index, 1));

            var style = component.Find("div").GetAttribute("style");
            StringAssert.Contains(style, "--flip-duration: 12.5ms");
            StringAssert.Contains(style, "--flip-stagger-delay: 2.5ms");
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [TestMethod]
    public void NegativeTimingValuesAreRejected()
    {
        using var context = new BunitContext();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(-1))));
    }

    [TestMethod]
    public void ActiveRunKeepsItsOriginalTimingWhenParametersChange()
    {
        using var context = new BunitContext();
        SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        IRenderedComponent<FlipWrapper> component = context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(500))
            .Add(x => x.Stagger, TimeSpan.FromMilliseconds(50))
            .Add(x => x.Index, 2));

        component.Render(parameters => parameters
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(100))
            .Add(x => x.Stagger, TimeSpan.FromMilliseconds(10))
            .Add(x => x.Index, 1));

        var style = component.Find("div").GetAttribute("style");
        StringAssert.Contains(style, "--flip-duration: 500ms");
        StringAssert.Contains(style, "--flip-stagger-delay: 100ms");
    }

    [TestMethod]
    public void UntargetedTokenStartsWhenComponentBecomesTargeted()
    {
        using var context = new BunitContext();
        SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        IRenderedComponent<ShakeWrapper> component = context.Render<ShakeWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.IsTarget, false));

        Assert.IsFalse(component.Find("div").ClassList.Contains("active"));
        component.Render(parameters => parameters.Add(x => x.IsTarget, true));
        Assert.IsTrue(component.Find("div").ClassList.Contains("active"));
    }

    [TestMethod]
    public async Task BusyTriggerIsIgnoredEvenIfTargetChanges()
    {
        using var context = new BunitContext();
        JSRuntimeInvocationHandler<string> observation = SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<ShakeWrapper> component = context.Render<ShakeWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(20))
            .Add(x => x.OnAnimationComplete, () => completed.TrySetResult()));

        component.Render(parameters => parameters
            .Add(x => x.AnimationToken, 2)
            .Add(x => x.IsTarget, false));
        observation.SetResult("completed");
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(3));
        component.Render(parameters => parameters.Add(x => x.IsTarget, true));

        Assert.IsFalse(component.Find("div").ClassList.Contains("active"));
    }

    [TestMethod]
    public async Task CompletionCallbackFailureReachesRenderer()
    {
        using var context = new BunitContext();
        JSRuntimeInvocationHandler<string> observation = SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        var failure = new InvalidOperationException("Completion failed");
        context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.Zero)
            .Add(x => x.OnAnimationComplete, () => throw failure));

        observation.SetResult("completed");
        Exception reported = await context.Renderer.UnhandledException.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.AreSame(failure, reported);
    }

    [TestMethod]
    public async Task DisposingDuringAnimationDoesNotInvokeCompletion()
    {
        using var context = new BunitContext();
        JSRuntimeInvocationHandler<string> observation = SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        int completions = 0;
        context.Render<FlipWrapper>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(20))
            .Add(x => x.OnAnimationComplete, () => completions++));

        await context.DisposeComponentsAsync();
        observation.SetResult("completed");
        await Task.Yield();

        Assert.AreEqual(0, completions);
    }

    [TestMethod]
    public void CustomEffectUsesTheSameTriggerAndTimingContract()
    {
        using var context = new BunitContext();
        SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        IRenderedComponent<CustomEffect> component = context.Render<CustomEffect>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(125)));

        Assert.IsTrue(component.Find("div").ClassList.Contains("active"));
        StringAssert.Contains(component.Find("div").GetAttribute("style"), "--custom-duration: 125ms");
    }

    private sealed class CustomEffect : AnimationWrapperBase
    {
        protected override string AnimationName => "custom";

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", ActiveClass?.ToString());
            builder.AddAttribute(2, "style", WrapperStyle);
            builder.AddElementReferenceCapture(3, element => AnimationElement = element);
            builder.AddContent(4, ChildContent);
            builder.CloseElement();
        }
    }

    private static BunitJSModuleInterop SetupAnimation(BunitContext context)
    {
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/animation.js");
        module.Mode = JSRuntimeMode.Loose;
        return module;
    }

    private static async Task VerifyBusyTriggerIsIgnored<T>() where T : AnimationWrapperBase
    {
        using var context = new BunitContext();
        JSRuntimeInvocationHandler<string> observation = SetupAnimation(context).Setup<string>(invocation => invocation.Identifier == "waitForAnimation");
        int completions = 0;
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<T> component = context.Render<T>(parameters => parameters
            .Add(x => x.AnimationToken, 1)
            .Add(x => x.Duration, TimeSpan.FromMilliseconds(20))
            .Add(x => x.OnAnimationComplete, () =>
            {
                completions++;
                completed.TrySetResult();
            }));

        Assert.IsTrue(component.Find("div").ClassList.Contains("active"));
        component.Render(parameters => parameters.Add(x => x.AnimationToken, 2));
        observation.SetResult("completed");
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(3));

        component.Render();
        Assert.IsFalse(component.Find("div").ClassList.Contains("active"));
        Assert.AreEqual(1, completions);
    }
}