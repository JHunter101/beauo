namespace Beauo.Style.Tests;

[TestClass]
public sealed class ButtonGroupDocumentationTests
{
    [TestMethod]
    public void ButtonGroupDocumentationPageRendersSelectionExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/button-group");

        IRenderedComponent<App> app = context.Render<App>();
        app.Find("h1").TextContent.Trim().ShouldBe("ButtonGroup");

        AngleSharp.Dom.IElement example = app.Find("#button-group-example");
        example.QuerySelectorAll("input[type='radio']").Length.ShouldBe(3);
        example.QuerySelector("dl dt")!.TextContent.Trim().ShouldBe("Alignment");
        example.QuerySelector("dl dd")!.TextContent.Trim().ShouldBe("Left");

        app.FindAll("#button-group-example input[type='radio']")[1].Change(true);

        app.Find("#button-group-example dl dd")!.TextContent.Trim().ShouldBe("Center");
    }
}
