using Beauo.Components;
using Beauo.Types.Contents;
using Beauo.Types.Style.Classes;
using Beauo.Types.Style.Variables;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ShapeColorTests
{
    [TestMethod]
    public void NamedColorShapesUseLightSurfacesAndDarkText()
    {
        using var context = new BunitContext();
        (BgColorVar Color, string Name)[] colors =
        [
            (BgColorVar.Grey, "grey"),
            (BgColorVar.Red, "red"),
            (BgColorVar.Orange, "orange"),
            (BgColorVar.Yellow, "yellow"),
            (BgColorVar.Green, "green"),
            (BgColorVar.Cyan, "cyan"),
            (BgColorVar.Blue, "blue"),
            (BgColorVar.Purple, "purple"),
            (BgColorVar.Pink, "pink")
        ];

        foreach ((BgColorVar color, string name) in colors)
        {
            IRenderedComponent<Shape> shape = context.Render<Shape>(parameters => parameters
                .Add(x => x.Type, ShapeClass.Tag)
                .Add(x => x.Content, new ShapeContent(color, name)));

            var element = shape.Find($".bg-color-{name}");
            StringAssert.Contains(element.GetAttribute("style")!, $"var(--rgb-{name}-surface)");
            StringAssert.Contains(element.GetAttribute("style")!, "--shape-foreground: color-mix(in srgb, var(--bg-border-color, color-mix(in srgb, var(--shape-background) 85%, black)) 50%, black)");
            Assert.IsNull(element.QuerySelector(".fg-color-dark"));
            Assert.AreEqual(name, element.QuerySelector("span")?.TextContent);
        }
    }
}
