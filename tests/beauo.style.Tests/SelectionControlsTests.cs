using AngleSharp.Dom;
using Beauo.Components;
using Beauo.Components.Settings;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class SelectionControlsTests
{
    [TestMethod]
    public void ToggleButtonReportsNextValueAndReflectsParentUpdates()
    {
        using var context = new BunitContext();
        var values = new List<bool>();
        IRenderedComponent<ToggleButton> component = context.Render<ToggleButton>(parameters => parameters
            .Add(control => control.Text, "Bold")
            .Add(control => control.Value, false)
            .Add(control => control.ValueChanged, value => values.Add(value)));

        Assert.AreEqual("false", component.Find("button").GetAttribute("aria-pressed"));
        component.Find("button").Click();
        CollectionAssert.AreEqual(new[] { true }, values);
        component.Render(parameters => parameters.Add(control => control.Value, true));
        Assert.AreEqual("true", component.Find("button").GetAttribute("aria-pressed"));
        component.Find("button").Click();
        CollectionAssert.AreEqual(new[] { true, false }, values);
    }

    [TestMethod]
    public void SwitchUsesLabeledCheckboxAndReportsChangedValue()
    {
        using var context = new BunitContext();
        var values = new List<bool>();
        IRenderedComponent<Switch> component = context.Render<Switch>(parameters => parameters
            .Add(control => control.Value, false)
            .Add(control => control.ValueChanged, value => values.Add(value))
            .AddChildContent("Notifications"));

        Assert.AreEqual("Notifications", component.Find("label").TextContent.Trim());
        var input = component.Find("input[type=checkbox][role=switch]");
        input.Change(true);
        CollectionAssert.AreEqual(new[] { true }, values);
        component.Render(parameters => parameters.Add(control => control.Value, true));
        Assert.IsTrue(component.Find("input").HasAttribute("checked"));
    }

    [TestMethod]
    public void ButtonGroupUsesOneNativeRadioGroupAndReportsSelection()
    {
        using var context = new BunitContext();
        var values = new List<string>();
        IRenderedComponent<ButtonGroup<string>> component = context.Render<ButtonGroup<string>>(parameters => parameters
            .Add(control => control.Label, "Alignment")
            .Add(control => control.Value, "Left")
            .Add(control => control.ValueChanged, value => values.Add(value))
            .Add(control => control.Options, new[] { "Left", "Center", "Right" })
            .Add(control => control.IsOptionDisabled, option => option == "Right"));

        Assert.AreEqual("Alignment", component.Find("legend").TextContent.Trim());
        IReadOnlyList<IElement> radios = component.FindAll("input[type=radio]");
        Assert.AreEqual(3, radios.Count);
        Assert.AreEqual(radios[0].GetAttribute("name"), radios[1].GetAttribute("name"));
        Assert.IsTrue(radios[0].HasAttribute("checked"));
        Assert.IsTrue(radios[2].HasAttribute("disabled"));
        radios[1].Change(true);
        CollectionAssert.AreEqual(new[] { "Center" }, values);
        component.Render(parameters => parameters.Add(control => control.Value, "Center"));
        Assert.IsTrue(component.FindAll("input[type=radio]")[1].HasAttribute("checked"));
    }

    [TestMethod]
    public void ButtonGroupsHaveIndependentRadioNamesAndSupportCustomLabels()
    {
        using var context = new BunitContext();
        IRenderedComponent<ButtonGroup<int>> first = context.Render<ButtonGroup<int>>(parameters => parameters
            .Add(control => control.Label, "First")
            .Add(control => control.Options, new[] { 1, 2 })
            .Add(control => control.ChildContent, option => builder => builder.AddContent(0, $"Option {option}")));
        IRenderedComponent<ButtonGroup<int>> second = context.Render<ButtonGroup<int>>(parameters => parameters
            .Add(control => control.Label, "Second")
            .Add(control => control.Options, new[] { 1, 2 }));

        Assert.AreNotEqual(first.Find("input").GetAttribute("name"), second.Find("input").GetAttribute("name"));
        CollectionAssert.AreEqual(new[] { "Option 1", "Option 2" }, first.FindAll("label").Select(label => label.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void DisabledControlsExposeNativeDisabledState()
    {
        using var context = new BunitContext();
        IRenderedComponent<ToggleButton> toggle = context.Render<ToggleButton>(parameters => parameters
            .Add(control => control.Text, "Bold").Add(control => control.IsDisabled, true));
        IRenderedComponent<Switch> sw = context.Render<Switch>(parameters => parameters
            .Add(control => control.IsDisabled, true).AddChildContent("Notifications"));
        IRenderedComponent<ButtonGroup<string>> group = context.Render<ButtonGroup<string>>(parameters => parameters
            .Add(control => control.Label, "Alignment")
            .Add(control => control.Options, new[] { "Left", "Right" })
            .Add(control => control.IsDisabled, true));

        Assert.IsTrue(toggle.Find("button").HasAttribute("disabled"));
        Assert.IsTrue(sw.Find("input").HasAttribute("disabled"));
        Assert.IsTrue(group.FindAll("input").All(input => input.HasAttribute("disabled")));
    }
}