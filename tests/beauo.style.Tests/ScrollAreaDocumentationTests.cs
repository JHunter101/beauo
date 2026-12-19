using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Web.Client;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ScrollAreaDocumentationTests
{
    [TestMethod]
    public void ScrollAreaExampleContainsEnoughContentToOverflow()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/scroll-area");

        IRenderedComponent<App> app = context.Render<App>();
        var scrollArea = app.Find("#scroll-area-overflow .scroll-area");

        Assert.AreEqual("max-height: 8rem;", scrollArea.GetAttribute("style"));
        Assert.IsGreaterThanOrEqualTo(9, scrollArea.QuerySelectorAll("p").Length);
        StringAssert.Contains(app.Find("#scroll-area-overflow pre code").TextContent, "<ScrollArea MaxHeight=\"8rem\">");
    }
}
