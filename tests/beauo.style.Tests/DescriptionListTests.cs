using Beauo.Components;
using Microsoft.AspNetCore.Components;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DescriptionListTests
{
    [TestMethod]
    public void DescriptionListRendersSemanticPairsWithComponentContent()
    {
        using var context = new BunitContext();
        RenderFragment childContent = builder =>
        {
            builder.OpenComponent<DescriptionListItem>(0);
            builder.AddAttribute(1, nameof(DescriptionListItem.Term), (RenderFragment)(term =>
                term.AddContent(0, "DateOnly")));
            builder.AddAttribute(2, nameof(DescriptionListItem.Description), (RenderFragment)(description =>
            {
                description.OpenComponent<Text>(0);
                description.AddAttribute(1, nameof(Text.ChildContent), (RenderFragment)(text =>
                    text.AddContent(0, "2026-07-19")));
                description.CloseComponent();
            }));
            builder.CloseComponent();

            builder.OpenComponent<DescriptionListItem>(3);
            builder.AddAttribute(4, nameof(DescriptionListItem.Term), (RenderFragment)(term =>
                term.AddContent(0, "TimeOnly")));
            builder.AddAttribute(5, nameof(DescriptionListItem.Description), (RenderFragment)(description =>
                description.AddContent(0, "09:30")));
            builder.CloseComponent();
        };

        var rendered = context.Render<DescriptionList>(parameters => parameters
            .Add(list => list.AdditionalAttributes, new Dictionary<string, object> { ["aria-live"] = "polite" })
            .Add(list => list.ChildContent, childContent));

        AngleSharp.Dom.IElement list = rendered.Find("dl");
        list.GetAttribute("aria-live").ShouldBe("polite");
        list.Children.Select(child => child.TagName).ShouldBe(["DIV", "DIV"]);
        list.Children.Select(child => child.ClassName).ShouldBe(["description-list-item", "description-list-item"]);
        list.QuerySelectorAll("dt").Select(term => term.TextContent).ShouldBe(["DateOnly", "TimeOnly"]);
        list.QuerySelectorAll("dd").Select(description => description.TextContent).ShouldBe(["2026-07-19", "09:30"]);
        list.Children[0].Children.Select(child => child.TagName).ShouldBe(["DT", "DD"]);
        list.Children[1].Children.Select(child => child.TagName).ShouldBe(["DT", "DD"]);
    }
}
