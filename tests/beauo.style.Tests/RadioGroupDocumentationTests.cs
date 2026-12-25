namespace Beauo.Style.Tests;

[TestClass]
public sealed class RadioGroupDocumentationTests
{
    [TestMethod]
    public void RadioGroupDocumentationPageRendersInteractiveExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/radio-group");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("RadioGroup"));

        AngleSharp.Dom.IElement example = app.Find("#radio-group-choice");
        AngleSharp.Dom.IElement[] choices = example.QuerySelectorAll("input[type='radio']").ToArray();
        choices.Length.ShouldBe(2);
        example.QuerySelector("[role='status'] dt")!.TextContent.Trim().ShouldBe("Selected plan");
        example.QuerySelector("[role='status'] dd")!.TextContent.Trim().ShouldBe("Standard");
        example.QuerySelector("pre code")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();

        app.FindAll("#radio-group-choice input[type='radio']")[1].Change(true);

        app.Find("#radio-group-choice [role='status'] dd").TextContent.Trim().ShouldBe("Plus");
        app.FindAll("#radio-group-choice input[type='radio']")[1].HasAttribute("checked").ShouldBeTrue();
    }
}
