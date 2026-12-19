using Beauo.Components;
using Beauo.Types.Style.Classes;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class InlineListTests
{
    [TestMethod]
    public void NestedListsUseTheirOwnMarkers()
    {
        using var context = new BunitContext();
        RenderFragment content = builder =>
        {
            builder.OpenComponent<InlineListItem>(0);
            builder.AddAttribute(1, nameof(InlineListItem.ChildContent), (RenderFragment)(item =>
            {
                item.AddContent(0, "Parent");
                item.OpenComponent<InlineList>(1);
                item.AddAttribute(2, nameof(InlineList.Marker), ListMarkerClass.Square);
                item.AddAttribute(3, nameof(InlineList.ChildContent), (RenderFragment)(nested =>
                {
                    nested.OpenComponent<InlineListItem>(0);
                    nested.AddAttribute(1, nameof(InlineListItem.ChildContent), (RenderFragment)(child => child.AddContent(0, "Child")));
                    nested.CloseComponent();
                }));
                item.CloseComponent();
            }));
            builder.CloseComponent();
        };

        var component = context.Render<InlineList>(parameters => parameters
            .Add(list => list.Marker, ListMarkerClass.Circle)
            .Add(list => list.ChildContent, content));

        var outer = component.Find("ul");
        var inner = component.Find("ul > li > ul");
        Assert.IsTrue(outer.ClassList.Contains("list-marker-circle"));
        Assert.IsTrue(inner.ClassList.Contains("list-marker-square"));
        Assert.IsFalse(inner.ClassList.Contains("list-marker-circle"));
        Assert.AreEqual("Child", inner.QuerySelector("li")!.TextContent);
    }

    [TestMethod]
    public void DefaultListDoesNotOverrideBrowserMarker()
    {
        using var context = new BunitContext();
        var component = context.Render<InlineList>(parameters => parameters.AddChildContent("Item"));

        Assert.IsFalse(component.Find("ul").HasAttribute("class"));
    }
}
