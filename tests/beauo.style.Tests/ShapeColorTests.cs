using System.Text.Json;
using Beauo.Types.Contents;
using Beauo.Types.Style.Classes;
using Beauo.Types.Style.Variables;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ShapeColorTests
{
    [TestMethod]
    public void EveryColorVariantHasAnAutomaticDarkThemeMapping()
    {
        using Stream manifestStream = typeof(App).Assembly.GetManifestResourceStream("Web.Client.DesignTokens.tokens.json")
            ?? throw new InvalidOperationException("The CSS design-token manifest resource is missing.");
        using JsonDocument manifest = JsonDocument.Parse(manifestStream);
        Dictionary<string, JsonElement> semanticColors = manifest.RootElement.GetProperty("semanticColors")
            .EnumerateArray()
            .ToDictionary(color => color.GetProperty("name").GetString()!, StringComparer.Ordinal);
        string[] families = ["grey", "red", "orange", "yellow", "green", "cyan", "blue", "violet", "pink"];
        string[] colorNames = manifest.RootElement.GetProperty("colors")
            .EnumerateArray()
            .Select(color => color.GetProperty("name").GetString()!)
            .ToArray();
        string[] expectedColorNames = families
            .SelectMany(family => new[] { $"{family}-light", family, $"{family}-dark" })
            .ToArray();

        CollectionAssert.AreEqual(expectedColorNames, colorNames);

        foreach (string family in families)
        {
            Assert.AreEqual($"{family}-light", semanticColors[family].GetProperty("dark").GetString());
            Assert.AreEqual($"{family}-dark", semanticColors[$"{family}-light"].GetProperty("dark").GetString());
            Assert.AreEqual($"{family}-light", semanticColors[$"{family}-dark"].GetProperty("dark").GetString());
        }

        Assert.IsFalse(semanticColors.Keys.Any(name => name.Contains("surface", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void ColorFamiliesExposeLightBackgroundAndDarkForegroundVariants()
    {
        (BgColorVar Background, FgColorVar Color, FgColorVar Light, FgColorVar Dark, string Name)[] colors =
        [
            (BgColorVar.Grey, FgColorVar.Grey, FgColorVar.GreyLight, FgColorVar.GreyDark, "grey"),
            (BgColorVar.Red, FgColorVar.Red, FgColorVar.RedLight, FgColorVar.RedDark, "red"),
            (BgColorVar.Orange, FgColorVar.Orange, FgColorVar.OrangeLight, FgColorVar.OrangeDark, "orange"),
            (BgColorVar.Yellow, FgColorVar.Yellow, FgColorVar.YellowLight, FgColorVar.YellowDark, "yellow"),
            (BgColorVar.Green, FgColorVar.Green, FgColorVar.GreenLight, FgColorVar.GreenDark, "green"),
            (BgColorVar.Cyan, FgColorVar.Cyan, FgColorVar.CyanLight, FgColorVar.CyanDark, "cyan"),
            (BgColorVar.Blue, FgColorVar.Blue, FgColorVar.BlueLight, FgColorVar.BlueDark, "blue"),
            (BgColorVar.Violet, FgColorVar.Violet, FgColorVar.VioletLight, FgColorVar.VioletDark, "violet"),
            (BgColorVar.Pink, FgColorVar.Pink, FgColorVar.PinkLight, FgColorVar.PinkDark, "pink")
        ];

        foreach ((BgColorVar background, FgColorVar color, FgColorVar light, FgColorVar dark, string name) in colors)
        {
            Assert.AreEqual($"var(--rgb-{name}-light)", background.AsValue);
            Assert.AreSame(dark, background.Accent);
            Assert.AreEqual($"var(--rgb-{name})", color.AsValue);
            Assert.AreEqual($"var(--rgb-{name}-light)", light.AsValue);
            Assert.AreEqual($"var(--rgb-{name}-dark)", dark.AsValue);
        }
    }

    [TestMethod]
    public void NamedColorShapesUseLightVariantsAndDarkText()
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
            (BgColorVar.Violet, "violet"),
            (BgColorVar.Pink, "pink")
        ];

        foreach ((BgColorVar color, string name) in colors)
        {
            IRenderedComponent<Shape> shape = context.Render<Shape>(parameters => parameters
                .Add(x => x.Type, ShapeClass.Tag)
                .Add(x => x.Content, new ShapeContent(color, name)));

            var element = shape.Find($".bg-color-{name}");
            StringAssert.Contains(element.GetAttribute("style")!, $"--shape-background: rgb(var(--rgb-{name}-light))");
            StringAssert.Contains(element.GetAttribute("style")!, $"--shape-foreground: rgb(var(--rgb-{name}-dark))");
            Assert.IsNull(element.QuerySelector(".fg-color-dark"));
            Assert.AreEqual(name, element.QuerySelector("span")?.TextContent);
        }
    }
}
