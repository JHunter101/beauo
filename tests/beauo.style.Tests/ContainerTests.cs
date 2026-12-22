namespace Beauo.Style.Tests;

[TestClass]
public sealed class ContainerTests
{
    [TestMethod]
    public void ContainerIsBorderedByDefault()
    {
        using var context = new BunitContext();
        IRenderedComponent<Container> component = context.Render<Container>(p => p
            .Add(x => x.Title, builder => builder.AddContent(0, "Title")));

        Assert.IsTrue(component.Find("section").ClassList.Contains("bordered"));
    }
}
