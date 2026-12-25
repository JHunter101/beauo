namespace Beauo.Style.Tests;

[TestClass]
public sealed class AlertTests
{
    [TestMethod]
    public void AlertDoesNotExposeAnnouncementOrDismissCallbacks()
    {
        Assert.IsNull(typeof(Alert).GetProperty("Announce"));
        Assert.IsNull(typeof(Alert).GetProperty("OnDismiss"));
    }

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
    [DataRow(ToastSeverity.Information, "rect")]
    [DataRow(ToastSeverity.Success, "rect")]
    [DataRow(ToastSeverity.Warning, "rect")]
    [DataRow(ToastSeverity.Error, "path")]
    public void SeverityIconUsesRequestedSurfaceShape(ToastSeverity severity, string expectedSurfaceElement)
    {
        using var context = new BunitContext();
        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Severity, severity));

        var surface = alert.Find(".alert-marker svg .alert-icon-surface");
        Assert.AreEqual(expectedSurfaceElement, surface.LocalName);
        if (severity == ToastSeverity.Error)
            Assert.AreEqual("M9.6 4.8Q12 .5 14.4 4.8L21.2 17.1Q23.1 20.5 19.2 20.5H4.8Q.9 20.5 2.8 17.1Z", surface.GetAttribute("d"));
        else
            Assert.AreEqual("5", surface.GetAttribute("rx"));

        Assert.AreEqual("white", alert.Find(".alert-marker svg .alert-icon-symbol").GetAttribute("stroke"));
        Assert.AreEqual("true", alert.Find(".alert-marker").GetAttribute("aria-hidden"));
    }

    [TestMethod]
    [DataRow(ToastSeverity.Information, "translate(-1.2 -1.2) scale(1.1)")]
    [DataRow(ToastSeverity.Success, null)]
    [DataRow(ToastSeverity.Warning, "translate(-2.4 -2.4) scale(1.2)")]
    [DataRow(ToastSeverity.Error, "translate(1.2 1.2) scale(0.9)")]
    public void InnerIconHasSeveritySpecificScale(ToastSeverity severity, string? expectedTransform)
    {
        using var context = new BunitContext();
        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Severity, severity));

        Assert.AreEqual(expectedTransform, alert.Find(".alert-marker svg .alert-icon-symbol").GetAttribute("transform"));
    }

    [TestMethod]
    public void DismissibleAlertHidesWhenDismissed()
    {
        using var context = new BunitContext();

        IRenderedComponent<Alert> alert = context.Render<Alert>(parameters => parameters
            .Add(x => x.Dismissible, true)
            .AddChildContent("Temporary message."));

        alert.Find("button").Click();

        Assert.AreEqual(0, alert.FindAll(".alert").Count);
    }
}