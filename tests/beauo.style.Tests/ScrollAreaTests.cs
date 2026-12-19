using AngleSharp.Dom;
using Beauo.Components;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ScrollAreaTests
{
    [TestMethod]
    public void DefaultMaxHeightAndChildContentAreRendered()
    {
        using var context = new BunitContext();

        IRenderedComponent<ScrollArea> component = context.Render<ScrollArea>(parameters => parameters
            .Add(scrollArea => scrollArea.ChildContent, builder => builder.AddContent(0, "Scrollable content")));

        IElement scrollArea = component.Find(".scroll-area");
        Assert.AreEqual("max-height: 20rem;", scrollArea.GetAttribute("style"));
        Assert.AreEqual("Scrollable content", scrollArea.TextContent);
    }

    [TestMethod]
    public void MaxHeightCanBeOverridden()
    {
        using var context = new BunitContext();

        IRenderedComponent<ScrollArea> component = context.Render<ScrollArea>(parameters => parameters
            .Add(scrollArea => scrollArea.MaxHeight, "12rem")
            .Add(scrollArea => scrollArea.ChildContent, builder => builder.AddContent(0, "Scrollable content")));

        Assert.AreEqual("max-height: 12rem;", component.Find(".scroll-area").GetAttribute("style"));
    }
}