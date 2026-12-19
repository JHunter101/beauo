using Beauo.Components.Feedback;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ToastHostTests
{
    [TestMethod]
    public void HostShowsOldestQueuedItemsNewestFirstAndCloseRevealsNext()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>();
        service.Show("First");
        service.Show("Second");
        service.Show("Third");
        service.Show("Fourth");
        host.WaitForAssertion(() => Assert.AreEqual(3, host.FindAll("[data-toast]").Count));

        IReadOnlyList<AngleSharp.Dom.IElement> items = host.FindAll("[data-toast]");
        StringAssert.Contains(items[0].TextContent, "Third");
        StringAssert.Contains(items[2].TextContent, "First");
        items[0].QuerySelector("button")!.Click();
        host.WaitForAssertion(() => StringAssert.Contains(host.Markup, "Fourth"));
        Assert.AreEqual(3, host.FindAll("[data-toast]").Count);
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
        Assert.IsNotNull(host.FindAll("[data-toast]")[0].QuerySelector("[data-toast-progress]"));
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
        StringAssert.Contains(host.FindAll("[data-toast]")[0].TextContent, "Older");
        StringAssert.Contains(host.FindAll("[data-toast]")[1].TextContent, "Newer");
    }

    [TestMethod]
    public void ErrorAnnouncementIsAssertiveAndQueuedItemsAnnounceWhenVisible()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        ToastService service = context.Services.GetRequiredService<ToastService>();
        IRenderedComponent<ToastHost> host = context.Render<ToastHost>(p => p.Add(x => x.MaxVisible, 1));
        Guid first = service.Show("Saved", ToastSeverity.Success);
        service.Show("Failed", ToastSeverity.Error);
        host.WaitForAssertion(() => StringAssert.Contains(host.Find("[aria-live=polite]").TextContent, "Saved"));
        Assert.AreEqual("", host.Find("[aria-live=assertive]").TextContent);
        service.Dismiss(first);
        host.WaitForAssertion(() => StringAssert.Contains(host.Find("[aria-live=assertive]").TextContent, "Failed"));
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