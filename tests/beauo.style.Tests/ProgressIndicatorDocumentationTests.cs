using Web.Client.Components.Documentation;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ProgressIndicatorDocumentationTests
{
    [TestMethod]
    public void FeedbackCatalogLinksToReferenceWithBothExamples()
    {
        ComponentNavigationGroup feedback = ComponentNavigation.Groups.Single(group => group.Name == "Feedback");
        Assert.IsTrue(feedback.Components.Any(component =>
            component.Name == "ProgressIndicator" && component.Href == "/components/feedback/progress-indicator"));

        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/progress-indicator");
        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() => Assert.AreEqual("ProgressIndicator", app.Find("h1").TextContent.Trim()));
        IElement bar = app.Find("#progress-linear [role=progressbar]");
        Assert.AreEqual("42", bar.GetAttribute("aria-valuenow"));
        Assert.IsFalse(string.IsNullOrWhiteSpace(bar.GetAttribute("aria-label")));
        IElement spinner = app.Find("#progress-circular [role=progressbar]");
        Assert.IsNull(spinner.GetAttribute("aria-valuenow"));
        Assert.IsFalse(string.IsNullOrWhiteSpace(spinner.GetAttribute("aria-label")));
        StringAssert.Contains(app.Find("#progress-linear code").TextContent, "Value=\"42\"");
        StringAssert.Contains(app.Find("#progress-circular code").TextContent, "ProgressIndicatorVariant.Circular");
    }

    [TestMethod]
    public void AnimatedExampleProgressesOverFiveSecondsAndResets()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/progress-indicator");
        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() => Assert.AreEqual("ProgressIndicator", app.Find("h1").TextContent.Trim()));
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        double Value() => double.Parse(app.Find("#progress-animated [role=progressbar]").GetAttribute("aria-valuenow")!, System.Globalization.CultureInfo.InvariantCulture);

        app.WaitForAssertion(() => Assert.IsTrue(Value() is >= 10 and <= 60), TimeSpan.FromSeconds(4));
        app.WaitForAssertion(() => Assert.AreEqual(100, Value()), TimeSpan.FromSeconds(6));
        Assert.IsTrue(stopwatch.Elapsed >= TimeSpan.FromSeconds(4), "The example completed too quickly.");
        app.WaitForAssertion(() => Assert.AreEqual(0, Value()), TimeSpan.FromSeconds(2));
        Assert.IsTrue(stopwatch.Elapsed < TimeSpan.FromSeconds(7), "The example did not reset after approximately five seconds.");
    }
}