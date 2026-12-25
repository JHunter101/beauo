using System.Diagnostics;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class LoaderDocumentationTests
{
    [TestMethod]
    [DataRow("/components/feedback/loader", "loader-states")]
    [DataRow("/feedback-demo", "loader")]
    public async Task LoadWaitsThenDisplaysReportAndCanBeReset(string route, string exampleId)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find($"#{exampleId}")));

        var example = app.Find($"#{exampleId}");
        IElement status = example.QuerySelector("[role=status]")!;
        Assert.AreEqual("DL", status.TagName);
        Assert.AreEqual(1, status.QuerySelectorAll("dt").Length);
        Assert.AreEqual(1, status.QuerySelectorAll("dd").Length);
        StringAssert.Contains(status.TextContent, "Ready to load");
        Assert.IsNull(example.QuerySelector("[role=progressbar]"));
        Stopwatch elapsed = Stopwatch.StartNew();
        Task load = example.QuerySelectorAll("button")[0].ClickAsync();
        app.WaitForAssertion(() =>
        {
            StringAssert.Contains(app.Find($"#{exampleId} [role=status]").TextContent, "Loading");
            IElement progress = app.Find($"#{exampleId} [role=progressbar]");
            Assert.AreEqual("Loading report", progress.GetAttribute("aria-label"));
            Assert.IsNull(progress.GetAttribute("aria-valuenow"));
        });
        Assert.IsFalse(load.IsCompleted);
        await load;
        Assert.IsGreaterThanOrEqualTo(TimeSpan.FromSeconds(2.5), elapsed.Elapsed);
        app.WaitForAssertion(() => StringAssert.Contains(app.Find($"#{exampleId} [role=status]").TextContent, "Loaded report"));
        Assert.IsNull(app.Find($"#{exampleId}").QuerySelector("[role=progressbar]"));

        app.FindAll($"#{exampleId} button")[1].Click();
        app.WaitForAssertion(() => StringAssert.Contains(app.Find($"#{exampleId} [role=status]").TextContent, "Ready to load"));
        Assert.IsNull(app.Find($"#{exampleId}").QuerySelector("[role=progressbar]"));
    }

    [TestMethod]
    [DataRow("/components/feedback/loader", "loader-states")]
    [DataRow("/feedback-demo", "loader")]
    public async Task ResetDuringLoadPreventsStaleReportFromAppearing(string route, string exampleId)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find($"#{exampleId}")));

        Task load = app.FindAll($"#{exampleId} button")[0].ClickAsync();
        app.WaitForAssertion(() => StringAssert.Contains(app.Find($"#{exampleId} [role=status]").TextContent, "Loading"));
        app.FindAll($"#{exampleId} button")[1].Click();
        Assert.IsNull(app.Find($"#{exampleId}").QuerySelector("[role=progressbar]"));
        await load;
        app.WaitForAssertion(() => StringAssert.Contains(app.Find($"#{exampleId} [role=status]").TextContent, "Ready to load"));
    }
}
