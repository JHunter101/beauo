using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Web.Client;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ComponentExampleRenderingTests
{
    [TestMethod]
    [DataRow("/components/visuals/shape", "shape-tag-variants", "<h3>Color tokens</h3>")]
    [DataRow("/components/layout/accordion", "accordion-example", "<p>Expanded: @_expanded</p>")]
    [DataRow("/components/feedback/dialog", "dialog-example", "OnClick=\"OpenDialog\"")]
    public void DisplaysMarkupFromTheLiveExample(string route, string exampleId, string expectedMarkup)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find($"#{exampleId} pre code")));

        StringAssert.Contains(app.Find($"#{exampleId} pre code").TextContent, expectedMarkup);
    }

    [TestMethod]
    public void AccordionCodeMatchesLiveSourceAndExcludesLegacySnippet()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/accordion");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#accordion-example pre code")));

        string code = app.Find("#accordion-example pre code").TextContent;
        StringAssert.Contains(code, "<Beauo.Components.Accordion @bind-IsExpanded=\"_expanded\">");
        StringAssert.Contains(code, "<p>Expanded: @_expanded</p>");
        Assert.IsFalse(code.Contains("<Accordion @bind-IsExpanded=\"expanded\">", StringComparison.Ordinal));
        Assert.IsFalse(code.Contains("private bool expanded", StringComparison.Ordinal));
    }
}
