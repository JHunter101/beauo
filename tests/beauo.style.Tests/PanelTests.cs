using AngleSharp.Dom;
using Beauo.Components;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class PanelTests
{
    private static RenderFragment Text(string text) => builder => builder.AddContent(0, text);

    [TestMethod]
    public void AccordionTogglesAccessiblePanelAndNotifies()
    {
        using var context = new BunitContext();
        var changes = new List<bool>();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p
            .Add(x => x.Header, Text("Account"))
            .Add(x => x.ChildContent, Text("Details"))
            .Add(x => x.IsExpandedChanged, value => changes.Add(value)));

        var button = component.Find("button");
        var panel = component.Find("#" + button.GetAttribute("aria-controls"));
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
        CollectionAssert.AreEqual(new[] { true, false }, changes);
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
    public void StaticPanelsRenderContentWithoutButtons()
    {
        using var context = new BunitContext();
        IRenderedComponent<ContentPanel> panel = context.Render<ContentPanel>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")));
        IRenderedComponent<HeaderPanel> header = context.Render<HeaderPanel>(p => p.Add(x => x.Header, Text("Only title")));
        StringAssert.Contains(panel.Markup, "Body");
        StringAssert.Contains(header.Markup, "Only title");
        Assert.AreEqual(0, panel.FindAll("button").Count + header.FindAll("button").Count);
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
    public void SingleGroupClosesInitiallyExpandedLaterItemsAndNotifies()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string>();
        void content(RenderTreeBuilder builder)
        {
            AddExpandedAccordion(builder, 0, "One", true, value => changes.Add("One:" + value));
            AddExpandedAccordion(builder, 5, "Two", true, value => changes.Add("Two:" + value));
        }

        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, content));
        component.WaitForAssertion(() => CollectionAssert.AreEqual(new[] { "true", "false" }, component.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray()));
        CollectionAssert.AreEqual(new[] { "Two:False" }, changes);
    }

    [TestMethod]
    public void ExternalOpeningDisplacesExpandedItemWithoutEchoingTheNewValue()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string>();
        RenderFragment Items(bool secondOpen) => builder =>
        {
            AddExpandedAccordion(builder, 0, "One", true, value => changes.Add("One:" + value));
            AddExpandedAccordion(builder, 5, "Two", secondOpen, value => changes.Add("Two:" + value));
        };
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, Items(false)));
        component.Render(p => p.Add(x => x.ChildContent, Items(true)));
        component.WaitForAssertion(() => CollectionAssert.AreEqual(new[] { "false", "true" }, component.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray()));
        CollectionAssert.AreEqual(new[] { "One:False" }, changes);
    }

    [TestMethod]
    public void MixingPanelTypesIsRejected()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        static void content(RenderTreeBuilder builder)
        {
            AddAccordion(builder, 0, "One");
            builder.OpenComponent<HeaderPanel>(5);
            builder.AddAttribute(6, nameof(HeaderPanel.Header), Text("Other"));
            builder.CloseComponent();
        }

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(() => context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, content)));
        StringAssert.Contains(exception.Message, "mixed");
    }

    [TestMethod]
    public void DisablingAccordionPreventsActivation()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")).Add(x => x.IsDisabled, true));
        Assert.IsTrue(component.Find("button").HasAttribute("disabled"));
        Assert.AreEqual("false", component.Find("button").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void BorderDefaultsAndOverridesAreExposedOnStandaloneAndGroup()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<HeaderPanel> standalone = context.Render<HeaderPanel>(p => p.Add(x => x.Header, Text("Title")));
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
                builder.AddAttribute(3, nameof(Accordion.IsExpanded), true);
                builder.CloseComponent();
            }
        };
        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, Items(false)));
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
    public void OpeningAnotherAccordionClosesDisabledExpandedItemAndNotifiesBoth()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string>();
        void content(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Accordion>(0);
            builder.AddAttribute(1, nameof(Accordion.Header), Text("Disabled"));
            builder.AddAttribute(2, nameof(Accordion.ChildContent), Text("Body"));
            builder.AddAttribute(3, nameof(Accordion.IsExpanded), true);
            builder.AddAttribute(4, nameof(Accordion.IsDisabled), true);
            builder.AddAttribute(5, nameof(Accordion.IsExpandedChanged), EventCallback.Factory.Create<bool>(this, value => changes.Add("Disabled:" + value)));
            builder.CloseComponent();
            AddExpandedAccordion(builder, 6, "Enabled", false, value => changes.Add("Enabled:" + value));
        }

        IRenderedComponent<PanelGroup> component = context.Render<PanelGroup>(p => p.Add(x => x.AllowMultiple, false).Add(x => x.ChildContent, content));
        component.FindAll("button")[1].Click();
        CollectionAssert.AreEqual(new[] { "false", "true" }, component.FindAll("button").Select(x => x.GetAttribute("aria-expanded")).ToArray());
        CollectionAssert.AreEqual(new[] { "Disabled:False", "Enabled:True" }, changes);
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
    public void AccordionHeadingLevelIsConfigurableAndValidated()
    {
        using var context = new BunitContext();
        IRenderedComponent<Accordion> component = context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")).Add(x => x.HeadingLevel, 2));
        Assert.AreEqual("2", component.Find("[role=heading]").GetAttribute("aria-level"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => context.Render<Accordion>(p => p.Add(x => x.Header, Text("Title")).Add(x => x.ChildContent, Text("Body")).Add(x => x.HeadingLevel, 7)));
    }

    [TestMethod]
    public void BoundGroupSurvivesParentRendersDuringDisplacementCallbacks()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<BoundGroupHost> host = context.Render<BoundGroupHost>();
        host.FindAll("button")[1].Click();
        CollectionAssert.AreEqual(new[] { "false", "true" }, host.FindAll("button").Select(button => button.GetAttribute("aria-expanded")).ToArray());
        CollectionAssert.AreEqual(new[] { "first:False", "second:True" }, host.Instance.Changes);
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

    [TestMethod]
    public void PanelContentCanContainAnIndependentPanelOfAnotherType()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<PanelGroup> group = context.Render<PanelGroup>(p => p.Add(x => x.ChildContent, builder =>
        {
            builder.OpenComponent<ContentPanel>(0);
            builder.AddAttribute(1, nameof(ContentPanel.Header), Text("Outer"));
            builder.AddAttribute(2, nameof(ContentPanel.ChildContent), (RenderFragment)(child =>
            {
                child.OpenComponent<Accordion>(0);
                child.AddAttribute(1, nameof(Accordion.Header), Text("Inner"));
                child.AddAttribute(2, nameof(Accordion.ChildContent), Text("Nested content"));
                child.CloseComponent();
            }));
            builder.CloseComponent();
        }));
        group.Find("button").Click();
        Assert.AreEqual("true", group.Find("button").GetAttribute("aria-expanded"));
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

    private static void AddExpandedAccordion(RenderTreeBuilder builder, int sequence, string label, bool expanded, Action<bool> changed)
    {
        builder.OpenComponent<Accordion>(sequence);
        builder.AddAttribute(sequence + 1, nameof(Accordion.Header), Text(label));
        builder.AddAttribute(sequence + 2, nameof(Accordion.ChildContent), Text(label + " content"));
        builder.AddAttribute(sequence + 3, nameof(Accordion.IsExpanded), expanded);
        builder.AddAttribute(sequence + 4, nameof(Accordion.IsExpandedChanged), EventCallback.Factory.Create<bool>(new object(), changed));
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

    private sealed class BoundGroupHost : ComponentBase
    {
        private bool _first = true;
        private bool _second;
        public List<string> Changes { get; } = [];

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<PanelGroup>(0);
            builder.AddAttribute(1, nameof(PanelGroup.AllowMultiple), false);
            builder.AddAttribute(2, nameof(PanelGroup.ChildContent), (RenderFragment)(child =>
            {
                AddExpandedAccordion(child, 0, "One", _first, value =>
                {
                    _first = value;
                    Changes.Add("first:" + value);
                    StateHasChanged();
                });
                AddExpandedAccordion(child, 5, "Two", _second, value =>
                {
                    _second = value;
                    Changes.Add("second:" + value);
                    StateHasChanged();
                });
            }));
            builder.CloseComponent();
        }
    }
}