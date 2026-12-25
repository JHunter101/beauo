namespace Beauo.Style.Tests;

[TestClass]
public sealed class TooltipDemoTests
{
    [TestMethod]
    public void AbilityKeywordsDescribeThemselvesWithTheirOwnTooltips()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/tooltip");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#tooltip-example")));
        IElement example = app.Find("#tooltip-example .component-example-demo");
        IElement[] keywords = example.QuerySelectorAll("button[aria-describedby]").ToArray();

        Assert.IsTrue(keywords.Length >= 3);
        Assert.AreEqual(keywords.Length, keywords.Select(keyword => keyword.GetAttribute("aria-describedby")).Distinct().Count());
        foreach (IElement keyword in keywords)
        {
            Assert.AreEqual("button", keyword.GetAttribute("type"));
            IElement? tooltip = example.QuerySelector($"[role='tooltip'][id='{keyword.GetAttribute("aria-describedby")}']");
            Assert.IsNotNull(tooltip);
            Assert.IsFalse(string.IsNullOrWhiteSpace(tooltip.TextContent));
            Assert.IsTrue(tooltip.HasAttribute("hidden"));
        }
    }

    [TestMethod]
    public void RichTooltipExampleConnectsNamedIconTriggerToDescription()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/tooltip");

        IRenderedComponent<App> app = context.Render<App>();
        IElement example = app.Find("#tooltip-rich-content .component-example-demo");
        IElement trigger = example.QuerySelector("button")!;
        IElement popup = example.QuerySelector("[role=tooltip]")!;

        Assert.IsTrue(app.FindComponents<Button>().Any(button => button.Find("button").GetAttribute("aria-label") == "Save information"));
        Assert.AreEqual("Save information", trigger.GetAttribute("aria-label"));
        Assert.IsNotNull(trigger.QuerySelector("svg[aria-hidden=true]"));
        Assert.AreEqual(popup.Id, trigger.GetAttribute("aria-describedby"));
        Assert.AreEqual("Automatically saved.", popup.QuerySelector("strong")?.TextContent);
    }

    [TestMethod]
    public void TooltipExampleUsesBeauoLayoutAndTypographyComponents()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/tooltip");

        IRenderedComponent<App> app = context.Render<App>();

        Assert.IsTrue(app.FindComponents<Column>().Any(column => column.Markup.Contains("Warden's Grasp", StringComparison.Ordinal)));
        Assert.IsTrue(app.FindComponents<Heading>().Any(heading => heading.Markup.Contains("Warden's Grasp", StringComparison.Ordinal)));
        Assert.IsTrue(app.FindComponents<Paragraph>().Any(paragraph => paragraph.Markup.Contains("Hindered", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void FeedbackDemoUsesBeauoRowsForActionControls()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/feedback-demo");

        IRenderedComponent<App> app = context.Render<App>();
        string[] controlRowHeadings = new[]
        {
            "#toast-notifications .component-example-demo .row",
            "#action-history .component-example-demo .row",
            "#loader .component-example-demo .row"
        }
            .Select(selector => app.Find(selector).PreviousElementSibling?.TextContent.Trim() ?? string.Empty)
            .ToArray();

        controlRowHeadings.ShouldBeEquivalentTo(new[] { "Toast controls", "Action history controls", "Loader states" });
    }
}
