namespace Beauo.Style.Tests;

[TestClass]
public sealed class MultiSelectTests
{
    [TestMethod]
    public void SearchFiltersOptionsAndPreservesSelectedValues()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Apple" };
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Pear" }));

        Assert.AreEqual(0, component.FindAll("input[type=search]").Count);
        var trigger = component.Find("button[aria-haspopup]");
        Assert.AreEqual("false", trigger.GetAttribute("aria-expanded"));
        Assert.AreEqual("Fruit", trigger.GetAttribute("aria-label"));
        Assert.AreEqual("1 selected", component.Find("#" + trigger.GetAttribute("aria-describedby")).TextContent.Trim());
        trigger.Click();
        Assert.AreEqual("true", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));
        component.Find("input[type=search]").Input("PEA");

        Assert.AreEqual("Pear", component.Find(".option-items label").TextContent.Trim());
        Assert.AreEqual(1, component.FindAll(".option-items input[type=checkbox]").Count);
        Assert.IsTrue(component.Instance.Values.Contains("apple"));

        component.Find("input[type=search]").Input(string.Empty);

        Assert.AreEqual(2, component.FindAll(".option-items input[type=checkbox]").Count);
        Assert.IsTrue(component.FindAll(".option-items input[type=checkbox]")[0].HasAttribute("checked"));
    }

    [TestMethod]
    public void ToggleOptionEmitsComparerPreservingHashSet()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "alpha" };
        HashSet<string>? emitted = null;
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, value => emitted = value)
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "ALPHA", "Beta" }));

        component.Find("button[aria-haspopup]").Click();
        component.FindAll(".option-items input[type=checkbox]")[1].Change(true);
        Assert.AreEqual("true", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));

        Assert.IsNotNull(emitted);
        Assert.AreSame(StringComparer.OrdinalIgnoreCase, emitted.Comparer);
        Assert.IsTrue(emitted.SetEquals(new[] { "Alpha", "Beta" }));
        Assert.IsTrue(selected.SetEquals(new[] { "alpha" }));
    }

    [TestMethod]
    public void SearchUsesCustomOptionText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        FruitKind[] options = new[] { FruitKind.Apple, FruitKind.Pear };
        IRenderedComponent<MultiSelect<FruitKind>> component = context.Render<MultiSelect<FruitKind>>(parameters => parameters
            .Add(control => control.Values, new HashSet<FruitKind>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, options)
            .Add(control => control.SearchTextSelector, option => option == FruitKind.Apple ? "Golden apple" : "Green pear")
            .Add(control => control.ChildContent, option => builder => builder.AddContent(0, option == FruitKind.Apple ? "Golden apple" : "Green pear")));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("green");

        Assert.AreEqual("Green pear", component.Find(".option-items label").TextContent.Trim());
        Assert.AreEqual(1, component.FindAll(".option-items input[type=checkbox]").Count);
    }

    [TestMethod]
    public void DisabledOptionsAndControlExposeDisabledState()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "Locked", "Open" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        component.Find("button[aria-haspopup]").Click();
        Assert.IsTrue(component.FindAll(".option-items input[type=checkbox]")[0].HasAttribute("disabled"));
        Assert.IsFalse(component.FindAll(".option-items input[type=checkbox]")[1].HasAttribute("disabled"));
        component.Find("input[type=search]").Input("Open");
        component.Render(parameters => parameters.Add(control => control.IsDisabled, true));

        Assert.IsTrue(component.Find("button[aria-haspopup]").HasAttribute("disabled"));
        Assert.AreEqual("false", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll("input[type=search]").Count);
        component.Render(parameters => parameters.Add(control => control.IsDisabled, false));
        component.Find("button[aria-haspopup]").Click();
        Assert.AreEqual(2, component.FindAll(".option-items input[type=checkbox]").Count);
    }

    [TestMethod]
    public void DisabledOptionsCannotEmitSelectionChanges()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool changed = false;
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => changed = true)
            .Add(control => control.Label, "Options")
            .Add(control => control.Options, new[] { "Locked", "Open" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        component.Find("button[aria-haspopup]").Click();
        component.FindAll(".option-items input[type=checkbox]")[0].Change(true);
        Assert.IsFalse(changed);

        component.Render(parameters => parameters.Add(control => control.IsDisabled, true));
        Assert.AreEqual(0, component.FindAll("input[type=checkbox]").Count);
        Assert.IsFalse(changed);
    }

    [TestMethod]
    public void NoMatchesAreReportedAccessiblyWithoutLosingSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var selected = new HashSet<string> { "Apple" };
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Pear" }));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("not found");

        Assert.AreEqual("No options match this search.", component.Find("[role=status]").TextContent.Trim());
        Assert.AreEqual(0, component.FindAll("input[type=checkbox]").Count);
        Assert.IsTrue(component.Instance.Values.Contains("Apple"));

        component.Find("input[type=search]").Input(string.Empty);
        Assert.AreEqual(2, component.FindAll(".option-items input[type=checkbox]").Count);
        component.Find("input[type=search]").KeyDown("Escape");
        Assert.AreEqual(0, component.FindAll("input[type=search]").Count);
        component.Find("button[aria-haspopup]").Click();
        Assert.AreEqual(2, component.FindAll(".option-items input[type=checkbox]").Count);
        component.Find("button[aria-label='Close options']").Click();
        Assert.AreEqual("false", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll("input[type=search]").Count);

        IRenderedComponent<MultiSelect<string>> empty = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Empty")
            .Add(control => control.Options, Array.Empty<string>()));

        Assert.IsTrue(empty.Find("button[aria-haspopup]").HasAttribute("disabled"));
    }

    [TestMethod]
    public void SelectAllAddsOnlyMatchingEnabledOptionsAndPreservesHiddenSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        HashSet<string>? emitted = null;
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Pear" };
        var component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, value => emitted = value)
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Apricot", "Pear" })
            .Add(control => control.IsOptionDisabled, option => option == "Apricot"));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("ap");
        component.Find(".select-all input[type=checkbox]").Change(true);

        Assert.IsNotNull(emitted);
        Assert.AreSame(StringComparer.OrdinalIgnoreCase, emitted.Comparer);
        Assert.IsTrue(emitted.SetEquals(new[] { "Apple", "Pear" }));
        Assert.IsTrue(selected.SetEquals(new[] { "Pear" }));
        component.Render(parameters => parameters.Add(control => control.Values, emitted));
        Assert.IsTrue(component.Find(".select-all input[type=checkbox]").HasAttribute("checked"));
        component.Find(".select-all input[type=checkbox]").Change(false);
        Assert.IsTrue(emitted!.SetEquals(new[] { "Pear" }));
    }

    [TestMethod]
    public void SelectAllEmitsOneCompleteSelectionWithoutChangingControlledValues()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var selected = new HashSet<string> { "Hidden" };
        var emissions = new List<HashSet<string>>();
        var component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, selected)
            .Add(control => control.ValuesChanged, value => emissions.Add(value))
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Apricot", "Locked", "Hidden" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("ap");
        component.Find(".select-all input[type=checkbox]").Change(true);

        Assert.AreEqual(1, emissions.Count);
        Assert.IsTrue(emissions[0].SetEquals(new[] { "Apple", "Apricot", "Hidden" }));
        Assert.IsTrue(selected.SetEquals(new[] { "Hidden" }));
    }

    [TestMethod]
    public void SelectAllReflectsUncheckedMixedAndCheckedEnabledOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js");
        module.Mode = JSRuntimeMode.Loose;
        var component = context.Render<MultiSelect<string>>(parameters => parameters
            .Add(control => control.Values, new HashSet<string>())
            .Add(control => control.ValuesChanged, _ => { })
            .Add(control => control.Label, "Fruit")
            .Add(control => control.Options, new[] { "Apple", "Pear", "Locked" })
            .Add(control => control.IsOptionDisabled, option => option == "Locked"));

        component.Find("button[aria-haspopup]").Click();
        Assert.IsFalse(component.Find(".select-all input").HasAttribute("checked"));
        Assert.IsNull(component.Find(".select-all input").GetAttribute("aria-checked"));
        component.Render(parameters => parameters.Add(control => control.Values, new HashSet<string> { "Apple" }));
        Assert.AreEqual("mixed", component.Find(".select-all input").GetAttribute("aria-checked"));
        Assert.AreEqual(true, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
        component.Render(parameters => parameters.Add(control => control.Values, new HashSet<string> { "Apple", "Pear" }));
        Assert.IsTrue(component.Find(".select-all input").HasAttribute("checked"));
        Assert.IsNull(component.Find(".select-all input").GetAttribute("aria-checked"));
        Assert.AreEqual(false, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
        component.Find("input[type=search]").Input("Locked");
        Assert.IsTrue(component.Find(".select-all input").HasAttribute("disabled"));
    }

    private enum FruitKind
    {
        Apple,
        Pear
    }
}