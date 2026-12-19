using AngleSharp.Dom;
using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class TooltipTests
{
    [TestMethod]
    public void TriggerCanDescribeItselfWithTheUniqueTooltipId()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment trigger(string id) => builder =>
        {
            builder.OpenComponent<Beauo.Components.Button>(0);
            builder.AddAttribute(1, "aria-describedby", id);
            builder.AddAttribute(2, "Text", "Help");
            builder.CloseComponent();
        };
        IRenderedComponent<Tooltip> first = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Helpful information")
            .Add(component => component.ChildContent, trigger));
        IRenderedComponent<Tooltip> second = context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, "Other information")
            .Add(component => component.ChildContent, trigger));

        IElement popup = first.Find("[role=tooltip]");
        Assert.AreEqual("Helpful information", popup.TextContent);
        Assert.IsTrue(popup.HasAttribute("hidden"));
        Assert.AreEqual(popup.Id, first.Find("button").GetAttribute("aria-describedby"));
        Assert.AreNotEqual(popup.Id, second.Find("[role=tooltip]").Id);
    }

    [TestMethod]
    public void TooltipRequiresNonemptyText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Assert.ThrowsExactly<ArgumentException>(() => context.Render<Tooltip>(parameters => parameters
            .Add(component => component.Text, " ")
            .Add(component => component.ChildContent, _ => builder => builder.AddContent(0, "Help"))));
    }
}