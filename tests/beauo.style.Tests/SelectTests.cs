using Beauo.Components.Settings;
using Bunit;

namespace beauo.style.Tests;

[TestClass]
public sealed class SelectTests
{
    [TestMethod]
    public void SearchFiltersOptionsCaseInsensitivelyWithoutChangingSelection()
    {
        using var context = new BunitContext();
        var changedValues = new System.Collections.Generic.List<string>();
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.ValueChanged, value => changedValues.Add(value))
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana", "Apricot" }));

        component.Find("input[type='search']").Input("ap");

        CollectionAssert.AreEqual(
            new[] { "Apple", "Apricot" },
            component.FindAll("select option").Select(option => option.TextContent).ToArray());
        Assert.AreEqual("Apple", component.Instance.Value);
        Assert.AreEqual(0, changedValues.Count);

        component.Find("select").Change("Apricot");

        CollectionAssert.AreEqual(new[] { "Apricot" }, changedValues);
    }

    [TestMethod]
    public void SearchAndSelectHaveAccessibleNames()
    {
        using var context = new BunitContext();
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.ValueChanged, _ => { })
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana" }));

        Assert.AreEqual("Search Fruit options", component.Find("input[type='search']").GetAttribute("aria-label"));
        Assert.AreEqual("Fruit", component.Find("select").GetAttribute("aria-label"));
    }

    [TestMethod]
    public void SearchUsesProvidedTextForCustomOptionLabels()
    {
        using var context = new BunitContext();
        FruitKind[] options = new[] { FruitKind.Apple, FruitKind.Pear };
        IRenderedComponent<Select<FruitKind>> component = context.Render<Select<FruitKind>>(parameters => parameters
            .Add(select => select.Value, options[0])
            .Add(select => select.ValueChanged, _ => { })
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, options)
            .Add(select => select.SearchTextSelector, option => option == FruitKind.Apple ? "Golden apple" : "Green pear")
            .Add(select => select.ChildContent, option => builder => builder.AddContent(0, option == FruitKind.Apple ? "Golden apple" : "Green pear")));

        component.Find("input[type='search']").Input("green");

        CollectionAssert.AreEqual(
            new[] { "Green pear" },
            component.FindAll("select option").Select(option => option.TextContent).ToArray());
    }

    private enum FruitKind
    {
        Apple,
        Pear
    }
}