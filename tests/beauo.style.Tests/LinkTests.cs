namespace Beauo.Style.Tests;

[TestClass]
public sealed class LinkTests
{
    [TestMethod]
    public void DisabledLinkIsUnavailableAndMarkedForDisabledStyling()
    {
        using var context = new BunitContext();

        IRenderedComponent<Link> component = context.Render<Link>(parameters => parameters
            .Add(link => link.Href, "/target")
            .Add(link => link.Text, "Unavailable")
            .Add(link => link.IsDisabled, true));

        IElement link = component.Find("a");
        Assert.IsFalse(link.HasAttribute("href"));
        Assert.AreEqual("true", link.GetAttribute("aria-disabled"));
        Assert.AreEqual("-1", link.GetAttribute("tabindex"));
        Assert.AreEqual("true", link.GetAttribute("data-disabled"));
    }

    [TestMethod]
    public void DisabledLinkAsButtonUsesDisabledNativeButton()
    {
        using var context = new BunitContext();

        IRenderedComponent<Link> component = context.Render<Link>(parameters => parameters
            .Add(link => link.Href, "/target")
            .Add(link => link.Text, "Unavailable")
            .Add(link => link.IsDisabled, true)
            .Add(link => link.AsButton, true));

        Assert.AreEqual(0, component.FindAll("a").Count);
        Assert.IsTrue(component.Find("button").HasAttribute("disabled"));
    }
}
