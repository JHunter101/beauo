using Beauo.Components;
using Beauo.Components.Layout;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class BreadcrumbTests
{
    [TestMethod]
    public void LongPathShowsFirstAndLastItemsWithCollapsedMiddle()
    {
        using var context = new BunitContext();
        IRenderedComponent<Breadcrumb> component = context.Render<Breadcrumb>(parameters => parameters
            .Add(breadcrumb => breadcrumb.Label, "Page location")
            .Add(breadcrumb => breadcrumb.Items, Path())
            .Add(breadcrumb => breadcrumb.MaxVisibleItems, 4));

        CollectionAssert.AreEqual(new[] { "Home", "Laptops" },
            component.FindAll("li:not([inert]) a").Select(link => link.TextContent.Trim()).ToArray());
        Assert.AreEqual(1, component.FindAll("button[aria-expanded='false']").Count);
        Assert.IsTrue(component.Find("[aria-current='page']").TextContent.Contains("Model Z"));
    }

    [TestMethod]
    public void ActivatingCollapsedItemsRevealsTheWholePath()
    {
        using var context = new BunitContext();
        IRenderedComponent<Breadcrumb> component = context.Render<Breadcrumb>(parameters => parameters
            .Add(breadcrumb => breadcrumb.Label, "Page location")
            .Add(breadcrumb => breadcrumb.Items, Path())
            .Add(breadcrumb => breadcrumb.MaxVisibleItems, 4));

        component.Find("button[aria-expanded='false']").Click();

        CollectionAssert.AreEqual(new[] { "Home", "Products", "Computers", "Laptops" },
            component.FindAll("a").Select(link => link.TextContent.Trim()).ToArray());
        var collapseButton = component.Find("button[aria-expanded='true']");
        Assert.AreEqual("Hide 2 breadcrumb items", collapseButton.GetAttribute("aria-label"));
        Assert.AreEqual(1, collapseButton.QuerySelectorAll("svg").Length);

        collapseButton.Click();

        Assert.AreEqual(2, component.FindAll("li[inert][aria-hidden='true']").Count);
        Assert.AreEqual("Show 2 hidden breadcrumb items", component.Find("button[aria-expanded='false']").GetAttribute("aria-label"));
        CollectionAssert.AreEqual(new[] { "Home", "Laptops" },
            component.FindAll("li:not([inert]) a").Select(link => link.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void CollapsedAncestorsRemainInertAndCanBeReopenedDuringClosing()
    {
        using var context = new BunitContext();
        IRenderedComponent<Breadcrumb> component = context.Render<Breadcrumb>(parameters => parameters
            .Add(breadcrumb => breadcrumb.Label, "Page location")
            .Add(breadcrumb => breadcrumb.Items, Path()));

        Assert.AreEqual(2, component.FindAll("li[inert][aria-hidden='true']").Count);

        component.Find("button").Click();
        Assert.AreEqual(0, component.FindAll("li[inert]").Count);

        component.Find("button").Click();
        Assert.AreEqual(2, component.FindAll("li[inert][aria-hidden='true']").Count);

        component.Find("button").Click();
        Assert.AreEqual(0, component.FindAll("li[inert]").Count);
        Assert.AreEqual("true", component.Find("button").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void ShortPathDoesNotShowCollapseControlAndMarksCurrentPage()
    {
        using var context = new BunitContext();
        IRenderedComponent<Breadcrumb> component = context.Render<Breadcrumb>(parameters => parameters
            .Add(breadcrumb => breadcrumb.Label, "Page location")
            .Add(breadcrumb => breadcrumb.Items, Path().Take(3).ToArray()));

        Assert.AreEqual(0, component.FindAll("button").Count);
        CollectionAssert.AreEqual(new[] { "Home", "Products" },
            component.FindAll("a").Select(link => link.TextContent.Trim()).ToArray());
        Assert.AreEqual("page", component.Find("[aria-current]").GetAttribute("aria-current"));
    }

    private static IReadOnlyList<BreadcrumbItem> Path()
    => [
        new("Home", "/"),
        new("Products", "/products"),
        new("Computers", "/products/computers"),
        new("Laptops", "/products/computers/laptops"),
        new("Model Z", "/products/computers/laptops/model-z")
    ];
}