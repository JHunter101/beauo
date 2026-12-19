using Beauo.Components.Feedback;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class AlertTests
{
    [TestMethod]
    public void AlertRendersSeverityTitleAndContent()
    {
        using var context = new BunitContext();

        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Severity, ToastSeverity.Warning)
            .Add(x => x.Title, "Review required")
            .AddChildContent("<p>Check the submitted values.</p>"));

        Assert.IsNotNull(alert.Find(".alert.warning"));
        Assert.AreEqual("Review required", alert.Find(".alert-title").TextContent.Trim());
        StringAssert.Contains(alert.Find(".alert-content").TextContent, "Check the submitted values.");
        Assert.AreEqual("polite", alert.Find("[role=status]").GetAttribute("aria-live"));
    }

    [TestMethod]
    public void ErrorAlertUsesAssertiveAnnouncement()
    {
        using var context = new BunitContext();

        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Severity, ToastSeverity.Error)
            .AddChildContent("Payment failed."));

        Assert.IsNotNull(alert.Find("[role=alert][aria-live=assertive]"));
    }

    [TestMethod]
    public void DismissibleAlertCallsCallbackAndDisappears()
    {
        using var context = new BunitContext();
        bool dismissed = false;

        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Dismissible, true)
            .Add(x => x.OnDismiss, () => dismissed = true)
            .AddChildContent("Temporary message."));

        alert.Find("button").Click();

        Assert.IsTrue(dismissed);
        Assert.AreEqual(0, alert.FindAll(".alert").Count);
    }
}