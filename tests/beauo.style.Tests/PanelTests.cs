namespace Beauo.Style.Tests;

[TestClass]
public sealed class PanelTests
{
    private static RenderFragment Text(string text) => builder => builder.AddContent(0, text);

    [TestMethod]
    public void AccordionTogglesAccessiblePanelAndAllowsActivation()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p
            .Add(x => x.Header, Text("Account"))
            .Add(x => x.ChildContent, Text("Details")));

        var button = component.Find("button");
        var panel = component.Find("#" + button.GetAttribute("aria-controls"));
        Assert.IsFalse(button.HasAttribute("disabled"));
        Assert.AreEqual("false", button.GetAttribute("aria-expanded"));
        Assert.IsTrue(panel.HasAttribute("inert"));
        Assert.AreEqual("true", panel.GetAttribute("aria-hidden"));
        Assert.IsFalse(panel.ClassList.Contains("expanded"));
        button.Click();
        Assert.AreEqual("true", button.GetAttribute("aria-expanded"));
        Assert.IsFalse(panel.HasAttribute("inert"));
        Assert.AreEqual("false", panel.GetAttribute("aria-hidden"));
        Assert.IsTrue(panel.ClassList.Contains("expanded"));
        button.Click();
        Assert.AreEqual("false", button.GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void AccordionKeepsContentInsideClippedGridItemWhenCollapsed()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p
            .Add(x => x.Header, Text("Title"))
            .Add(x => x.ChildContent, Text("Body")));

        Assert.AreEqual("Body", component.Find(".panel-content > .panel-content-inner > .panel-content-body").TextContent);
    }

    [TestMethod]
    public void GroupCanAllowMultipleOrEnforceSingleOpen()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, TwoAccordions()));
        IReadOnlyList<IElement> buttons = component.FindAll("button");
        buttons[0].Click();
        buttons[1].Click();
        Assert.AreEqual("false", component.FindAll("button")[0].GetAttribute("aria-expanded"));
        Assert.AreEqual("true", component.FindAll("button")[1].GetAttribute("aria-expanded"));
        component.FindAll("button")[1].Click();
        Assert.AreEqual("false", component.FindAll("button")[1].GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void MultipleModeKeepsBothItemsOpen()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, TwoAccordions()));
        component.FindAll("button")[0].Click();
        component.FindAll("button")[1].Click();
        CollectionAssert.AreEqual(new[] { "true", "true" }, component.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray());
    }

    [TestMethod]
    public void BorderDefaultsAndOverridesAreExposedOnAccordionAndGroup()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Accordion> standalone = context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")));
        Assert.IsTrue(standalone.Find("section").ClassList.Contains("bordered"));
        standalone.Render(p => p.Add(x => x.Bordered, false));
        Assert.IsFalse(standalone.Find("section").ClassList.Contains("bordered"));
        IRenderedComponent<PanelGroup> group = context.Render<PanelGroup>(p => p.Add(x => x.Bordered, false).Add(x => x.ChildContent, TwoAccordions()));
        Assert.IsFalse(group.Find(".panel-group").ClassList.Contains("bordered"));
        Assert.AreEqual(0, group.FindAll("section.bordered").Count);
    }

    [TestMethod]
    public void ClosingAndReopeningPreservesChildState()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, builder =>
        {
            builder.OpenComponent<Counter>(0);
            builder.CloseComponent();
        }));
        component.Find("button").Click();
        component.Find("[data-counter]").Click();
        component.Find("button").Click();
        component.Find("button").Click();
        Assert.AreEqual("1", component.Find("[data-counter]").TextContent);
    }

    [TestMethod]
    public async Task SwitchingToSingleModeKeepsFirstCurrentlyRenderedItemAfterReorder()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment Items(bool reverse) => builder =>
        {
            string[] labels = reverse ? new[] { "Two", "One" } : new[] { "One", "Two" };
            foreach (string label in labels)
            {
                builder.OpenComponent<Accordion>(0);
                builder.SetKey(label);
                builder.AddAttribute(1, nameof(Accordion.Header), Text(label));
                builder.AddAttribute(2, nameof(Accordion.ChildContent), Text("Body"));
                builder.CloseComponent();
            }
        };
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, Items(false)));
        component.FindAll("button")[0].Click();
        component.FindAll("button")[1].Click();
        component.Render(p => p.Add(x => x.ChildContent, Items(true)).Add(x => x.AllowMultiple, false));
        string[] ids = component.FindAll("section[data-beauo-panel]").Select(item => item.GetAttribute("data-beauo-panel")!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(ids));
        component.WaitForAssertion(() => CollectionAssert.AreEqual(new[] { "true", "false" }, component.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray()));
        Assert.AreEqual("Two", component.FindAll("button")[0].TextContent.Trim());
    }

    [TestMethod]
    public void NestedGroupsCoordinateIndependently()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        static void inner(RenderTreeBuilder builder)
        {
            builder.OpenComponent<PanelGroup>(0);
            builder.AddAttribute(1, nameof(PanelGroup.AllowMultiple), false);
            builder.AddAttribute(2, nameof(PanelGroup.ChildContent), TwoAccordions());
            builder.CloseComponent();
        }

        IRenderedComponent<PanelGroup> outer = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, builder =>
        {
            builder.OpenComponent<Accordion>(0);
            builder.AddAttribute(1, nameof(Accordion.Header), Text("Outer"));
            builder.AddAttribute(2, nameof(Accordion.ChildContent), (RenderFragment)inner);
            builder.CloseComponent();
        }));
        outer.FindAll("button")[0].Click();
        outer.FindAll("button")[1].Click();
        outer.FindAll("button")[2].Click();
        CollectionAssert.AreEqual(new[] { "true", "false", "true" }, outer.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray());
    }

    [TestMethod]
    public void UnrelatedRerenderDoesNotResetUnboundExpansion()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")));
        component.Find("button").Click();
        component.Render(p => p.Add(x => x.Header, Text("Changed title")));
        Assert.AreEqual("true", component.Find("button").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void AccordionButtonsHaveUniqueControlIds()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, TwoAccordions()));
        string?[] controls = component.FindAll("button").Select(button => button.GetAttribute("aria-controls")).ToArray();
        Assert.AreNotEqual(controls[0], controls[1]);
        foreach (string? id in controls)
        {
            Assert.AreEqual(1, component.FindAll($"[id='{id}']").Count);
        }
    }

    [TestMethod]
    public void AccordionHeaderCanProvideItsOwnHeadingSemantics()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p
            .Add(x => x.Header, builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "role", "heading");
                builder.AddAttribute(2, "aria-level", "2");
                builder.AddContent(3, "Title");
                builder.CloseElement();
            })
            .Add(x => x.ChildContent, Text("Body")));

        Assert.IsNull(component.Find(".panel-heading").GetAttribute("role"));
        Assert.AreEqual("2", component.Find(".panel-heading span[role=heading]").GetAttribute("aria-level"));
        Assert.AreEqual("Title", component.Find(".panel-heading").TextContent.Trim());
    }

    [TestMethod]
    public void RemovingExpandedItemDoesNotOpenRemainingItem()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        RenderFragment Items(bool includeFirst) => builder =>
        {
            if (includeFirst)
            {
                AddAccordion(builder, 0, "One");
            }

            AddAccordion(builder, 5, "Two");
        };
        IRenderedComponent<PanelGroup> group = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, Items(true)));
        group.FindAll("button")[0].Click();
        group.Render(p => p.Add(x => x.ChildContent, Items(false)));
        Assert.AreEqual("Two", group.Find("button").TextContent.Trim());
        Assert.AreEqual("false", group.Find("button").GetAttribute("aria-expanded"));
    }

    private static RenderFragment TwoAccordions() => builder =>
    {
        AddAccordion(builder, 0, "One");
        AddAccordion(builder, 5, "Two");
    };

    private static void AddAccordion(RenderTreeBuilder builder, int sequence, string label)
    {
        builder.OpenComponent<Accordion>(sequence);
        builder.AddAttribute(sequence + 1, nameof(Accordion.Header), Text(label));
        builder.AddAttribute(sequence + 2, nameof(Accordion.ChildContent), Text(label + " content"));
        builder.CloseComponent();
    }

    private sealed class Counter : ComponentBase
    {
        private int _value;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "data-counter", "");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, () => _value++));
            builder.AddContent(3, _value);
            builder.CloseElement();
        }
    }
}
