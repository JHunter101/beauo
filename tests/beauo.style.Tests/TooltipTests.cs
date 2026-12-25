namespace Beauo.Style.Tests;

[TestClass]
public sealed class TooltipTests
{
    [TestMethod]
    public void TriggerCanDescribeItselfWithTheUniqueTooltipId()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment trigger(string id) => builder =>
        {
            builder.OpenComponent<Button>(0);
            builder.AddAttribute(1, "aria-describedby", id);
            builder.AddAttribute(2, "Text", "Help");
            builder.CloseComponent();
        };
        IRenderedComponent<Tooltip> first = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Helpful information")
            .Add(component => component.ChildContent, trigger));
        IRenderedComponent<Tooltip> second = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Other information")
            .Add(component => component.ChildContent, trigger));

        IElement popup = first.Find("[role=tooltip]");
        Assert.AreEqual("Helpful information", popup.TextContent);
        Assert.IsTrue(popup.HasAttribute("hidden"));
        Assert.AreEqual(popup.Id, first.Find("button").GetAttribute("aria-describedby"));
        Assert.AreNotEqual(popup.Id, second.Find("[role=tooltip]").Id);
    }

    [TestMethod]
    public void TooltipRequiresNonemptyText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Assert.ThrowsExactly<ArgumentException>(() => context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, " ")
            .Add(component => component.ChildContent, _ => builder => builder.AddContent(0, "Help"))));
    }

    [TestMethod]
    public void TooltipRendersRichContentForAnIconTrigger()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment<string> trigger = id => builder =>
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "aria-label", "Help");
            builder.AddAttribute(2, "aria-describedby", id);
            builder.OpenElement(3, "svg");
            builder.AddAttribute(4, "aria-hidden", "true");
            builder.CloseElement();
            builder.CloseElement();
        };
        RenderFragment tooltipContent = builder =>
        {
            builder.OpenElement(0, "strong");
            builder.AddContent(1, "Helpful information");
            builder.CloseElement();
        };

        var tooltip = context.Render(builder =>
        {
            builder.OpenComponent<Tooltip>(0);
            builder.AddAttribute(1, "ChildContent", trigger);
            builder.AddAttribute(2, "TooltipContent", tooltipContent);
            builder.CloseComponent();
        });

        IElement popup = tooltip.Find("[role=tooltip]");
        Assert.AreEqual("Helpful information", popup.QuerySelector("strong")?.TextContent);
        Assert.IsTrue(popup.HasAttribute("hidden"));
        Assert.AreEqual(popup.Id, tooltip.Find("button").GetAttribute("aria-describedby"));
        Assert.IsNotNull(tooltip.Find("button svg"));
    }

    [TestMethod]
    public void RichContentTakesPrecedenceAndCanBeReplacedWithText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment content = builder => builder.AddContent(0, "Rich description");
        IRenderedComponent<Tooltip> tooltip = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Text description")
            .Add(component => component.TooltipContent, content)
            .Add(component => component.ChildContent, _ => builder => builder.AddContent(0, "Help")));

        Assert.AreEqual("Rich description", tooltip.Find("[role=tooltip]").TextContent.Trim());

        tooltip.Render(parameters => parameters.Add(component => component.TooltipContent, (RenderFragment?)null));

        Assert.AreEqual("Text description", tooltip.Find("[role=tooltip]").TextContent.Trim());
    }

    [TestMethod]
    public void PinnableTooltipExposesDialogControlsAndResizeOption()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tooltip> tooltip = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Details")
            .Add(component => component.Pinnable, true)
            .Add(component => component.Resize, TooltipResize.Both)
            .Add(component => component.ChildContent, _ => builder => builder.AddContent(0, "Help")));

        IElement popup = tooltip.Find("[role=dialog]");
        Assert.AreEqual("both", popup.GetAttribute("data-resize"));
        IElement? pin = popup.QuerySelector("[aria-label='Pin tooltip']");
        Assert.IsNotNull(pin?.QuerySelector("svg"));
        Assert.IsNotNull(pin?.Closest(".tooltip-header"));
        Assert.IsNull(popup.QuerySelector("button[aria-label='Move pinned tooltip']"));
    }

    [TestMethod]
    public void HeaderRendersOnlyForTitleOrPinning()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment<string> trigger = _ => builder => builder.AddContent(0, "Help");
        var tooltip = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Details")
            .Add(component => component.ChildContent, trigger));
        Assert.IsNull(tooltip.Find("[role=tooltip]").QuerySelector(".tooltip-header"));
        tooltip.Render(parameters => parameters.Add(component => component.Title, "Ability details"));
        Assert.AreEqual("Ability details", tooltip.Find(".tooltip-header").TextContent.Trim());
    }
}