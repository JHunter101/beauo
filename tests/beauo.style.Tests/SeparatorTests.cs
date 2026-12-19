using AngleSharp.Dom;
using Beauo.Components;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class SeparatorTests
{
    [TestMethod]
    public void DefaultSeparatorRendersAHorizontalRule()
    {
        using var context = new BunitContext();

        IRenderedComponent<Separator> separator = context.Render<Separator>();

        separator.MarkupMatches("<hr />");
    }

    [TestMethod]
    public void TextIsDisplayedAndNamesTheSeparator()
    {
        using var context = new BunitContext();

        IRenderedComponent<Separator> separator = context.Render<Separator>(parameters => parameters
            .Add(component => component.Text, "Or continue with"));

        IElement rule = separator.Find("[role=separator]");
        Assert.AreEqual("Or continue with", rule.GetAttribute("aria-label"));
        Assert.AreEqual("Or continue with", rule.TextContent.Trim());
    }

    [TestMethod]
    public void TextCanChangeAndBeCleared()
    {
        using var context = new BunitContext();
        IRenderedComponent<Separator> separator = context.Render<Separator>(parameters => parameters
            .Add(component => component.Text, "First"));

        separator.Render(parameters => parameters.Add(component => component.Text, "Second"));

        IElement rule = separator.Find("[role=separator]");
        Assert.AreEqual("Second", rule.GetAttribute("aria-label"));
        Assert.AreEqual("Second", rule.TextContent.Trim());

        separator.Render(parameters => parameters.Add(component => component.Text, "  "));

        separator.MarkupMatches("<hr />");
    }
}