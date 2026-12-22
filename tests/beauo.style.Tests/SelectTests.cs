namespace beauo.style.Tests;

[TestClass]
public sealed class SelectTests
{
    [TestMethod]
    public void DoesNotExposeIdParameter()
    {
        Assert.IsNull(typeof(Select<string>).GetProperty("Id"));
    }

    [TestMethod]
    public void OpeningSelectRevealsSearchAndSelectingFilteredOptionClosesIt()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changedValues = new System.Collections.Generic.List<string>();
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.ValueChanged, value => changedValues.Add(value))
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana", "Apricot" }));

        Assert.AreEqual(0, component.FindAll("input[type='search']").Count);
        component.Find("button[aria-haspopup]").Click();
        Assert.AreEqual("true", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));
        component.Find("input[type='search']").Input("ap");

        CollectionAssert.AreEqual(
            new[] { "Apple", "Apricot" },
            component.FindAll(".select-option").Select(option => option.TextContent.Trim()).ToArray());
        Assert.AreEqual("Apple", component.Instance.Value);
        Assert.AreEqual(0, changedValues.Count);

        component.FindAll(".select-option")[1].Click();
        CollectionAssert.AreEqual(new[] { "Apricot" }, changedValues);
        Assert.AreEqual(0, component.FindAll("input[type='search']").Count);
        component.Find("button[aria-haspopup]").Click();
        Assert.AreEqual(3, component.FindAll(".select-option").Count);
    }

    [TestMethod]
    public void SearchAndSelectHaveAccessibleNames()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.ValueChanged, _ => { })
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana" }));

        var trigger = component.Find("button[aria-haspopup]");
        Assert.AreEqual("Fruit", trigger.GetAttribute("aria-label"));
        var descriptionId = trigger.GetAttribute("aria-describedby");
        Assert.IsNotNull(descriptionId);
        Assert.AreEqual("Apple", component.Find($"#{descriptionId}").TextContent.Trim());
        trigger.Click();
        Assert.AreEqual("Search Fruit options", component.Find("input[type='search']").GetAttribute("aria-label"));
    }

    [TestMethod]
    public void SearchUsesProvidedTextForCustomOptionLabels()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        FruitKind[] options = new[] { FruitKind.Apple, FruitKind.Pear };
        IRenderedComponent<Select<FruitKind>> component = context.Render<Select<FruitKind>>(parameters => parameters
            .Add(select => select.Value, options[0])
            .Add(select => select.ValueChanged, _ => { })
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, options)
            .Add(select => select.SearchTextSelector, option => option == FruitKind.Apple ? "Golden apple" : "Green pear")
            .Add(select => select.ChildContent, option => builder => builder.AddContent(0, option == FruitKind.Apple ? "Golden apple" : "Green pear")));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type='search']").Input("green");

        CollectionAssert.AreEqual(
            new[] { "Green pear" },
            component.FindAll(".select-option").Select(option => option.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void NoMatchesCanBeClearedAndEscapeClosesDropdown()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana" }));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type='search']").Input("zzz");
        Assert.AreEqual(0, component.FindAll(".select-option").Count);
        Assert.IsNotNull(component.Find("[role='status']"));
        component.Find("input[type='search']").Input("");
        Assert.AreEqual(2, component.FindAll(".select-option").Count);
        component.Find("input[type='search']").KeyDown("Escape");
        Assert.AreEqual(0, component.FindAll("input[type='search']").Count);
    }

    [TestMethod]
    public void DisabledSelectCannotBeOpened()
    {
        using var context = new BunitContext();
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple" })
            .Add(select => select.IsDisabled, true));

        Assert.IsTrue(component.Find("button[aria-haspopup]").HasAttribute("disabled"));
        Assert.AreEqual(0, component.FindAll("input[type='search']").Count);
    }

    [TestMethod]
    public void DisablingAnOpenSelectClosesItAndClearsItsSearch()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(select => select.Value, "Apple")
            .Add(select => select.Label, "Fruit")
            .Add(select => select.Options, new[] { "Apple", "Banana" }));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type='search']").Input("apple");
        component.Render(parameters => parameters.Add(select => select.IsDisabled, true));
        Assert.AreEqual("false", component.Find("button[aria-haspopup]").GetAttribute("aria-expanded"));
        component.Render(parameters => parameters.Add(select => select.IsDisabled, false));
        Assert.AreEqual(0, component.FindAll("input[type='search']").Count);
        component.Find("button[aria-haspopup]").Click();
        Assert.AreEqual(2, component.FindAll(".select-option").Count);
    }

    private enum FruitKind
    {
        Apple,
        Pear
    }
}