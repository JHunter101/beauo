namespace Beauo.Style.Tests;

[TestClass]
public sealed class CheckboxStateTests
{
    [TestMethod]
    public void CheckboxDoesNotExposeManualMixedStateOrLabelContentParameters()
    {
        Assert.IsNull(typeof(Checkbox).GetProperty("IsIndeterminate"));
        Assert.IsNull(typeof(Checkbox).GetProperty("LabelContent"));
    }

    [TestMethod]
    public void CheckboxRequiresChildContentInsteadOfLabelParameter()
    {
        Assert.IsNull(typeof(Checkbox).GetProperty("Label"));
        var childContent = typeof(Checkbox).GetProperty("ChildContent");
        Assert.IsNotNull(childContent);
        Assert.IsTrue(Attribute.IsDefined(childContent, typeof(EditorRequiredAttribute)));
    }

    [TestMethod]
    public void CheckboxGeneratesStableDistinctIdsForLabels()
    {
        Assert.IsNull(typeof(Checkbox).GetProperty("Id"));
        using var context = new BunitContext();
        var first = context.Render<Checkbox>(parameters => parameters.AddChildContent("First"));
        var second = context.Render<Checkbox>(parameters => parameters.AddChildContent("Second"));
        var id = first.Find("input").Id;
        Assert.IsFalse(string.IsNullOrEmpty(id));
        Assert.AreEqual(id, first.Find("label").GetAttribute("for"));
        Assert.AreNotEqual(id, second.Find("input").Id);
        first.Render();
        Assert.AreEqual(id, first.Find("input").Id);
    }

    [TestMethod]
    public void CheckboxRendersRichChildContentInsideItsLabel()
    {
        using var context = new BunitContext();
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("<strong>Accept terms</strong>"));

        Assert.AreEqual("Accept terms", checkbox.Find("label strong").TextContent);
        Assert.AreEqual(checkbox.Find("input").Id, checkbox.Find("label").GetAttribute("for"));
    }

    [TestMethod]
    public void StandaloneCheckboxKeepsValueControlledByItsCaller()
    {
        using var context = new BunitContext();
        bool? changed = null;
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("Accept")
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, value => changed = value));

        checkbox.Find("input").Change(true);
        Assert.AreEqual(true, changed);
        Assert.IsFalse(checkbox.Instance.Value);
        Assert.IsFalse(checkbox.Find("input").HasAttribute("checked"));
    }

    [TestMethod]
    public void NestedCheckboxAggregatesAndUpdatesChildSelections()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js");
        module.Mode = JSRuntimeMode.Loose;
        bool first = true;
        bool second = false;
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "First")));
            builder.AddAttribute(2, "Value", first);
            builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => first = value));
            builder.CloseComponent();
            builder.OpenComponent<Checkbox>(4);
            builder.AddAttribute(5, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Second")));
            builder.AddAttribute(6, "Value", second);
            builder.AddAttribute(7, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => second = value));
            builder.CloseComponent();
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.WaitForAssertion(() => Assert.AreEqual("mixed", checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
        checkbox.WaitForAssertion(() => Assert.AreEqual(true, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]));
        Assert.AreEqual(3, checkbox.FindAll("input").Count);
        checkbox.FindAll("input")[0].Change(true);
        Assert.IsTrue(first);
        Assert.IsTrue(second);
        checkbox.WaitForAssertion(() => Assert.IsTrue(checkbox.FindAll("input")[0].HasAttribute("checked")));
        checkbox.WaitForAssertion(() => Assert.AreEqual(false, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]));
        checkbox.FindAll("input")[1].Change(false);
        Assert.IsFalse(first);
        checkbox.Render();
        checkbox.WaitForAssertion(() => Assert.AreEqual("mixed", checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
    }

    [TestMethod]
    public void BoundParentReflectsChildChanges()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var host = context.Render<BoundTree>();

        host.FindAll("input")[1].Change(true);
        Assert.IsFalse(host.Instance.All);
        host.FindAll("input")[2].Change(true);
        Assert.IsTrue(host.Instance.All);
        host.FindAll("input")[1].Change(false);
        Assert.IsFalse(host.Instance.All);
        host.FindAll("input")[0].Change(true);
        Assert.IsTrue(host.Instance.All);
        Assert.IsTrue(host.FindAll("input")[1].HasAttribute("checked"));
        Assert.IsTrue(host.FindAll("input")[2].HasAttribute("checked"));
        host.FindAll("input")[0].Change(false);
        Assert.IsFalse(host.Instance.All);
        Assert.IsFalse(host.FindAll("input")[1].HasAttribute("checked"));
        Assert.IsFalse(host.FindAll("input")[2].HasAttribute("checked"));
    }

    [TestMethod]
    public void NestedCheckboxRespectsAChildThatRejectsSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool? requested = null;
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Controlled")));
            builder.AddAttribute(2, "Value", false);
            builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => requested = value));
            builder.CloseComponent();
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.FindAll("input")[0].Change(true);
        Assert.AreEqual(true, requested);
        Assert.IsFalse(checkbox.FindAll("input")[1].HasAttribute("checked"));
        Assert.IsFalse(checkbox.FindAll("input")[0].HasAttribute("checked"));
    }

    [TestMethod]
    public void NestedCheckboxReflectsExternalChildValueChangesAndRemoval()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool first = true;
        bool showSecond = true;
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "First")));
            builder.AddAttribute(2, "Value", first);
            builder.CloseComponent();
            if (showSecond)
            {
                builder.OpenComponent<Checkbox>(3);
                builder.AddAttribute(4, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Second")));
                builder.CloseComponent();
            }
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.WaitForAssertion(() => Assert.AreEqual("mixed", checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
        first = false;
        checkbox.Render();
        checkbox.WaitForAssertion(() => Assert.IsNull(checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
        Assert.IsFalse(checkbox.FindAll("input")[0].HasAttribute("checked"));
        first = true;
        showSecond = false;
        checkbox.Render();
        checkbox.WaitForAssertion(() => Assert.IsTrue(checkbox.FindAll("input")[0].HasAttribute("checked")));
        Assert.AreEqual(2, checkbox.FindAll("input").Count);
    }

    [TestMethod]
    public void NestedCheckboxSkipsDisabledChildrenAcrossMultipleLevels()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool selected = false;
        bool disabledChanged = false;
        RenderFragment grandchildren = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Enabled")));
            builder.AddAttribute(2, "Value", selected);
            builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => selected = value));
            builder.CloseComponent();
            builder.OpenComponent<Checkbox>(4);
            builder.AddAttribute(5, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Disabled")));
            builder.AddAttribute(6, "IsDisabled", true);
            builder.AddAttribute(7, "ValueChanged", EventCallback.Factory.Create<bool>(this, _ => disabledChanged = true));
            builder.CloseComponent();
        };
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Group")));
            builder.AddAttribute(2, "Children", grandchildren);
            builder.CloseComponent();
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.FindAll("input")[0].Change(true);
        Assert.IsTrue(selected);
        Assert.IsFalse(disabledChanged);
        var inputs = checkbox.FindAll("input");
        Assert.IsTrue(inputs[0].HasAttribute("checked"));
        Assert.IsTrue(inputs[1].HasAttribute("checked"));
        Assert.IsTrue(inputs[2].HasAttribute("checked"));
        Assert.IsFalse(inputs[3].HasAttribute("checked"));
        Assert.IsTrue(inputs[3].HasAttribute("disabled"));
    }

    [TestMethod]
    public void UnboundParentAllowsBoundChildrenInEditContext()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool selected = false;
        var editContext = new EditContext(new object());
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "First")));
            builder.AddAttribute(2, "Value", selected);
            builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => selected = value));
            builder.AddAttribute(4, "ValueExpression", (System.Linq.Expressions.Expression<Func<bool>>)(() => selected));
            builder.CloseComponent();
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddCascadingValue(editContext)
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.FindAll("input")[0].Change(true);
        Assert.IsTrue(selected);
        Assert.IsTrue(editContext.IsModified(FieldIdentifier.Create(() => selected)));
    }

    [TestMethod]
    public void DisablingParentPreservesMixedStateAndDisablesChildren()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment children = builder =>
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "First")));
            builder.AddAttribute(2, "Value", true);
            builder.CloseComponent();
            builder.OpenComponent<Checkbox>(3);
            builder.AddAttribute(4, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Second")));
            builder.CloseComponent();
        };
        var checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("All")
            .Add(x => x.Children, children));

        checkbox.WaitForAssertion(() => Assert.AreEqual("mixed", checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
        checkbox.Render(parameters => parameters.Add(x => x.IsDisabled, true));
        checkbox.WaitForAssertion(() => Assert.AreEqual("mixed", checkbox.FindAll("input")[0].GetAttribute("aria-checked")));
        Assert.IsTrue(checkbox.FindAll("input").All(input => input.HasAttribute("disabled")));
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
    public void NestedExampleRendersChildrenOutsideTheParentLabel()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");
        var app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#checkbox-nested")));

        Assert.AreEqual(2, app.FindAll("#checkbox-nested .checkbox-tree-children input[type=checkbox]").Count);
        Assert.AreEqual(0, app.FindAll("#checkbox-nested label input").Count);
    }

    private sealed class BoundTree : ComponentBase
    {
        public bool All { get; set; }
        private bool _first;
        private bool _second;

        protected override void BuildRenderTree(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder)
        {
            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "All")));
            builder.AddAttribute(2, "Value", All);
            builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => All = value));
            builder.AddAttribute(4, "Children", (RenderFragment)(child =>
            {
                child.OpenComponent<Checkbox>(0);
                child.AddAttribute(1, "ChildContent", (RenderFragment)(label => label.AddContent(0, "First")));
                child.AddAttribute(2, "Value", _first);
                child.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => _first = value));
                child.CloseComponent();
                child.OpenComponent<Checkbox>(4);
                child.AddAttribute(5, "ChildContent", (RenderFragment)(label => label.AddContent(0, "Second")));
                child.AddAttribute(6, "Value", _second);
                child.AddAttribute(7, "ValueChanged", EventCallback.Factory.Create<bool>(this, value => _second = value));
                child.CloseComponent();
            }));
            builder.CloseComponent();
        }
    }
}
