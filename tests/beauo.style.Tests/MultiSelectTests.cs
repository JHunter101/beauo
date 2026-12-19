using Beauo.Components.Settings;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class MultiSelectTests
{
    [TestMethod]
    public void SearchFiltersOptionsAndPreservesSelectedValues()
    {
        using var context = new BunitContext();
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Apple" };
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Pear" }));

        component.Find("input[type=search]").Input("PEA");

        Assert.AreEqual("Pear", component.Find("label").TextContent.Trim());
        Assert.AreEqual(1, component.FindAll("input[type=checkbox]").Count);
        Assert.IsTrue(component.Instance.Values.Contains("apple"));

        component.Find("input[type=search]").Input(string.Empty);

        Assert.AreEqual(2, component.FindAll("input[type=checkbox]").Count);
        Assert.IsTrue(component.FindAll("input[type=checkbox]")[0].HasAttribute("checked"));
    }

    [TestMethod]
    public void ToggleOptionEmitsComparerPreservingHashSet()
    {
        using var context = new BunitContext();
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "alpha" };
        HashSet<string>? emitted = null;
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, value => emitted = value)
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "ALPHA", "Beta" }));

        component.FindAll("input[type=checkbox]")[1].Change(true);

        Assert.IsNotNull(emitted);
        Assert.AreSame(StringComparer.OrdinalIgnoreCase, emitted.Comparer);
        Assert.IsTrue(emitted.SetEquals(new[] { "Alpha", "Beta" }));
        Assert.IsTrue(selected.SetEquals(new[] { "alpha" }));
    }

    [TestMethod]
    public void SearchUsesCustomOptionText()
    {
        using var context = new BunitContext();
        FruitKind[] options = new[] { FruitKind.Apple, FruitKind.Pear };
        IRenderedComponent<MultiSelect<FruitKind>> component = context.Render<MultiSelect<FruitKind>>(parameters => parameters
            .Add(control => control.Values, new HashSet<FruitKind>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, options)
            .Add(control => control.SearchTextSelector, option => option == FruitKind.Apple ? "Golden apple" : "Green pear")
            .Add(control => control.ChildContent, option => builder => builder.AddContent(0, option == FruitKind.Apple ? "Golden apple" : "Green pear")));

        component.Find("input[type=search]").Input("green");

        Assert.AreEqual("Green pear", component.Find("label").TextContent.Trim());
        Assert.AreEqual(1, component.FindAll("input[type=checkbox]").Count);
    }

    [TestMethod]
    public void DisabledOptionsAndControlExposeDisabledState()
    {
        using var context = new BunitContext();
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "Locked", "Open" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        Assert.IsTrue(component.FindAll("input[type=checkbox]")[0].HasAttribute("disabled"));
        Assert.IsFalse(component.FindAll("input[type=checkbox]")[1].HasAttribute("disabled"));
        Assert.IsFalse(component.Find("input[type=search]").HasAttribute("disabled"));

        component.Render(parameters => parameters.Add(control => control.IsDisabled, true));

        Assert.IsTrue(component.Find("input[type=search]").HasAttribute("disabled"));
        Assert.IsTrue(component.FindAll("input[type=checkbox]").All(input => input.HasAttribute("disabled")));
    }

    [TestMethod]
    public void DisabledOptionsCannotEmitSelectionChanges()
    {
        using var context = new BunitContext();
        bool changed = false;
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => changed = true)
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "Locked", "Open" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        component.FindAll("input[type=checkbox]")[0].Change(true);
        Assert.IsFalse(changed);

        component.Render(parameters => parameters.Add(control => control.IsDisabled, true));
        component.FindAll("input[type=checkbox]")[1].Change(true);
        Assert.IsFalse(changed);
    }

    [TestMethod]
    public void NoMatchesAreReportedAccessiblyWithoutLosingSelection()
    {
        using var context = new BunitContext();
        var selected = new HashSet<string> { "Apple" };
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Pear" }));

        component.Find("input[type=search]").Input("not found");

        Assert.AreEqual("No options match this search.", component.Find("[role=status]").TextContent.Trim());
        Assert.AreEqual(0, component.FindAll("input[type=checkbox]").Count);
        Assert.IsTrue(component.Instance.Values.Contains("Apple"));

        component.Find("input[type=search]").Input(string.Empty);
        Assert.AreEqual(2, component.FindAll("input[type=checkbox]").Count);

        IRenderedComponent<MultiSelect<string>> empty = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Empty")
            .Add(control => control.Options, Array.Empty<string>()));

        Assert.AreEqual("No options match this search.", empty.Find("[role=status]").TextContent.Trim());
    }

    private enum FruitKind
    {
        Apple,
        Pear
    }
}