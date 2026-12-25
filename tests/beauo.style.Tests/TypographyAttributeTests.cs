namespace Beauo.Style.Tests;

[TestClass]
public sealed class TypographyAttributeTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    public void HeadingForwardsHtmlAttributesWithoutLosingAlignment(int level)
    {
        using var context = new BunitContext();
        RenderFragment content = builder =>
        {
            builder.OpenComponent<Heading>(0);
            builder.AddAttribute(1, "Level", level);
            builder.AddAttribute(2, "id", "example-heading");
            builder.AddAttribute(3, "class", "custom-heading");
            builder.AddAttribute(4, "aria-label", "Example heading");
            builder.AddAttribute(5, "ChildContent", (RenderFragment)(child => child.AddContent(0, "Heading")));
            builder.CloseComponent();
        };

        var rendered = context.Render(content);
        IElement heading = rendered.Find($"h{level}#example-heading");
        heading.ClassList.ShouldContain("text-left");
        heading.ClassList.ShouldContain("custom-heading");
        heading.GetAttribute("aria-label").ShouldBe("Example heading");
        heading.TextContent.ShouldBe("Heading");
    }

    [TestMethod]
    public void ParagraphForwardsHtmlAttributesWithoutLosingAlignment()
    {
        using var context = new BunitContext();
        RenderFragment content = builder =>
        {
            builder.OpenComponent<Paragraph>(0);
            builder.AddAttribute(1, "id", "example-status");
            builder.AddAttribute(2, "class", "demo-status");
            builder.AddAttribute(3, "role", "status");
            builder.AddAttribute(4, "aria-live", "polite");
            builder.AddAttribute(5, "ChildContent", (RenderFragment)(child => child.AddContent(0, "Ready")));
            builder.CloseComponent();
        };

        var rendered = context.Render(content);
        IElement paragraph = rendered.Find("p#example-status");
        paragraph.ClassList.ShouldContain("text-left");
        paragraph.ClassList.ShouldContain("demo-status");
        paragraph.GetAttribute("role").ShouldBe("status");
        paragraph.GetAttribute("aria-live").ShouldBe("polite");
        paragraph.TextContent.ShouldBe("Ready");
    }

    [TestMethod]
    public void ParagraphUpdatesAttributesAndPreservesAlignment()
    {
        using var context = new BunitContext();
        IRenderedComponent<Paragraph> paragraph = context.Render<Paragraph>(parameters => parameters
            .Add(component => component.AdditionalAttributes, new Dictionary<string, object> { ["CLASS"] = "first" })
            .AddChildContent("Status"));

        paragraph.Find("p").ClassList.ShouldContain("first");
        paragraph.Render(parameters => parameters.Add(component => component.AdditionalAttributes,
            new Dictionary<string, object> { ["class"] = "second", ["role"] = "status" }));

        IElement element = paragraph.Find("p");
        element.ClassList.ShouldContain("text-left");
        element.ClassList.ShouldContain("second");
        element.ClassList.ShouldNotContain("first");
        element.GetAttribute("role").ShouldBe("status");
    }

    [TestMethod]
    public void ButtonDocumentationRendersNamedExamplesAndLiveStatus()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        IElement example = app.Find("#button-variants");
        example.GetAttribute("aria-labelledby").ShouldBe("button-variants-heading");
        example.QuerySelector("h2#button-variants-heading")!.TextContent.Trim().ShouldBe("Button variants and sizes");
        app.Find("#button-variants button").Click();
        app.Find("#button-variants p.demo-status[role='status']").TextContent.Trim().ShouldBe("Button activated.");
    }
}
