namespace Beauo.Style.Tests;

[TestClass]
public sealed class ComponentExampleRenderingTests
{
    [TestMethod]
    [DataRow("/components/visuals/shape", "shape-tag-variants", "<Heading Level=\"3\">Color tokens</Heading>")]
    [DataRow("/components/layout/accordion", "accordion-example", "<Header><span role=\"heading\" aria-level=\"2\">Account details</span></Header>")]
    [DataRow("/components/feedback/dialog", "dialog-example", "OnClick=\"OpenDialog\"")]
    public void DisplaysMarkupFromTheLiveExample(string route, string exampleId, string expectedMarkup)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.AddBeauoDialogs();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find($"#{exampleId} pre code")));

        StringAssert.Contains(app.Find($"#{exampleId} pre code").TextContent, expectedMarkup);
    }

    [TestMethod]
    [DataRow("/components/feedback/dialog", "#dialog-example button", "dialog.dialog", "Edit profile")]
    [DataRow("/components/feedback/drawer", "#drawer-placement-example button", "dialog.drawer.left", "Filters")]
    public void OverlayExamplesOpenAndClose(string route, string trigger, string overlay, string title)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.AddBeauoDialogs();
        context.Services.AddBeauoDrawers();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        var app = context.Render<App>();

        app.Find(trigger).Click();
        app.WaitForAssertion(() => Assert.AreEqual(title, app.Find($"{overlay} h2").TextContent));
        app.Find($"{overlay} button.dialog-close").Click();
        app.WaitForAssertion(() => Assert.AreEqual(0, app.FindAll(overlay).Count));
    }

    [TestMethod]
    public void AccordionCodeMatchesLiveSourceWithoutExternallyControlledState()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/accordion");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#accordion-example pre code")));

        string code = app.Find("#accordion-example pre code").TextContent;
        StringAssert.Contains(code, "<Accordion>");
        Assert.IsFalse(code.Contains("@bind-IsExpanded", StringComparison.Ordinal));
        Assert.IsFalse(code.Contains("IsDisabled", StringComparison.Ordinal));
    }
}
