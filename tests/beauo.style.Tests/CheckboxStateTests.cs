using Beauo.Components.Settings;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Beauo.Components.Feedback;
using Web.Client;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class CheckboxStateTests
{
    [TestMethod]
    public void IndeterminateCheckboxExposesMixedStateAndStillReportsChanges()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js");
        module.Mode = JSRuntimeMode.Loose;
        bool? changed = null;
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .Add(x => x.Label, "All items")
            .Add(x => x.IsIndeterminate, true)
            .Add(x => x.ValueChanged, value => changed = value));

        Assert.AreEqual("mixed", checkbox.Find("input").GetAttribute("aria-checked"));
        Assert.AreEqual(true, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
        checkbox.Find("input").Change(true);
        Assert.AreEqual(true, changed);
        checkbox.Render(parameters => parameters.Add(x => x.IsIndeterminate, false).Add(x => x.Value, true));
        Assert.IsNull(checkbox.Find("input").GetAttribute("aria-checked"));
        Assert.IsTrue(checkbox.Find("input").HasAttribute("checked"));
        Assert.AreEqual(false, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
        checkbox.Render(parameters => parameters.Add(x => x.IsIndeterminate, true).Add(x => x.IsDisabled, true));
        Assert.AreEqual("mixed", checkbox.Find("input").GetAttribute("aria-checked"));
        Assert.IsTrue(checkbox.Find("input").HasAttribute("disabled"));
        Assert.AreEqual(true, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
    }

    [TestMethod]
    public void NestedExampleUpdatesParentAndChildrenInBothDirections()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");
        var app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#checkbox-nested")));
        var inputs = app.FindAll("#checkbox-nested input[type=checkbox]");
        Assert.AreEqual(3, inputs.Count);
        Assert.AreEqual("mixed", inputs[0].GetAttribute("aria-checked"));
        inputs[0].Change(true);
        inputs = app.FindAll("#checkbox-nested input[type=checkbox]");
        Assert.IsTrue(inputs[1].HasAttribute("checked"));
        Assert.IsTrue(inputs[2].HasAttribute("checked"));
        Assert.IsNull(inputs[0].GetAttribute("aria-checked"));
        inputs[1].Change(false);
        inputs = app.FindAll("#checkbox-nested input[type=checkbox]");
        Assert.AreEqual("mixed", inputs[0].GetAttribute("aria-checked"));
        inputs[0].Change(false);
        inputs = app.FindAll("#checkbox-nested input[type=checkbox]");
        Assert.IsFalse(inputs[1].HasAttribute("checked"));
        Assert.IsFalse(inputs[2].HasAttribute("checked"));
        Assert.IsNull(inputs[0].GetAttribute("aria-checked"));
    }

    [TestMethod]
    public void NestedExampleUsesTreeBranchesInsteadOfBullets()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");
        var app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#checkbox-nested")));

        var tree = app.Find("#checkbox-nested .checkbox-tree-children");
        var branches = tree.QuerySelectorAll("li.checkbox-tree-branch");
        Assert.AreEqual(2, branches.Length);
        Assert.IsNotNull(tree.QuerySelector("li.checkbox-tree-branch:last-child"));
        StringAssert.Contains(app.Find("#checkbox-nested pre code").TextContent, "checkbox-tree-children");
    }
}
