using Beauo.Components.Feedback;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ToastHostTests
{
    [TestMethod]
    public void HostShowsEveryToastNewestFirstAndDismissesSelectedToast()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>(p => p.Add(x => x.MaxVisible, 1));
        service.Show("First");
        service.Show("Second");
        service.Show("Third");
        service.Show("Fourth", duration: TimeSpan.FromSeconds(5));
        host.WaitForAssertion(() => Assert.AreEqual(4, host.FindAll("[data-toast]").Count));

        IReadOnlyList<AngleSharp.Dom.IElement> items = host.FindAll("[data-toast]");
        StringAssert.Contains(items[0].TextContent, "Fourth");
        StringAssert.Contains(items[3].TextContent, "First");
        Assert.IsNotNull(items[0].QuerySelector("[data-toast-progress]"));
        items[0].QuerySelector("button")!.Click();
        host.WaitForAssertion(() => Assert.AreEqual(3, host.FindAll("[data-toast]").Count));
        Assert.IsFalse(host.Markup.Contains("Fourth"));
    }

    [TestMethod]
    public void TimedToastHasProgressAndPersistentToastDoesNot()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>();
        service.Show("Persistent");
        service.Show("Timed", duration: TimeSpan.FromSeconds(5));
        host.WaitForAssertion(() => Assert.AreEqual(2, host.FindAll("[data-toast]").Count));
        Assert.IsNotNull(host.FindAll("[data-toast]")[0].QuerySelector(".alert [data-toast-progress]"));
        Assert.IsNull(host.FindAll("[data-toast]")[1].QuerySelector("[data-toast-progress]"));
        Assert.IsNotNull(host.Find("[aria-live=polite]"));
        Assert.IsNotNull(host.Find("[aria-live=assertive]"));
    }

    [TestMethod]
    public void BottomPlacementPutsNewestClosestToBottom()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>(p => p.Add(x => x.Placement, ToastPlacement.BottomLeft));
        service.Show("Older");
        service.Show("Newer");
        host.WaitForAssertion(() => Assert.AreEqual(2, host.FindAll("[data-toast]").Count));
        Assert.IsNotNull(host.Find(".toast-host.bottom.left"));
        StringAssert.Contains(host.FindAll("[data-toast]")[0].TextContent, "Newer");
        StringAssert.Contains(host.FindAll("[data-toast]")[1].TextContent, "Older");
    }

    [TestMethod]
    public void ToastsUseMatchingAlertsWithoutDuplicateLiveRegions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>();
        service.Show("Info", ToastSeverity.Information);
        service.Show("Saved", ToastSeverity.Success);
        service.Show("Caution", ToastSeverity.Warning);
        service.Show("Failed", ToastSeverity.Error);
        host.WaitForAssertion(() => Assert.AreEqual(4, host.FindAll("[data-toast] [data-alert]").Count));
        Assert.AreEqual(1, host.FindAll("[data-toast] .alert.information").Count);
        Assert.AreEqual(1, host.FindAll("[data-toast] .alert.success").Count);
        Assert.AreEqual(1, host.FindAll("[data-toast] .alert.warning").Count);
        Assert.AreEqual(1, host.FindAll("[data-toast] .alert.error").Count);
        Assert.AreEqual(0, host.FindAll("[data-toast] [aria-live]").Count);
        StringAssert.Contains(host.Find("[aria-live=polite]").TextContent, "Saved");
        StringAssert.Contains(host.Find("[aria-live=assertive]").TextContent, "Failed");
    }

    [TestMethod]
    public void LiveRegionTracksEveryVisibleMessageAndRemovesDismissedOnes()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>();
        Guid first = service.Show("First", ToastSeverity.Information);
        service.Show("Second", ToastSeverity.Information);
        host.WaitForAssertion(() => Assert.AreEqual(2, host.FindAll("[aria-live=polite] span").Count));
        StringAssert.Contains(host.Find("[aria-live=polite]").TextContent, "First");
        StringAssert.Contains(host.Find("[aria-live=polite]").TextContent, "Second");
        service.Dismiss(first);
        host.WaitForAssertion(() => Assert.AreEqual(1, host.FindAll("[aria-live=polite] span").Count));
        Assert.IsFalse(host.Find("[aria-live=polite]").TextContent.Contains("First"));
    }
}