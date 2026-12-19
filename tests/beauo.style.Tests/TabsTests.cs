using AngleSharp.Dom;
using Beauo.Components;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class TabsTests
{
    [TestMethod]
    public void SelectingAnotherTabKeepsBothPanelsMounted()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Account sections")
            .Add(tabs => tabs.ChildContent, builder =>
            {
                builder.OpenComponent<Tab>(0);
                builder.AddAttribute(1, nameof(Tab.Id), "profile");
                builder.AddAttribute(2, nameof(Tab.Label), "Profile");
                builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child =>
                {
                    child.OpenComponent<Counter>(0);
                    child.CloseComponent();
                }));
                builder.CloseComponent();
                builder.OpenComponent<Tab>(4);
                builder.AddAttribute(5, nameof(Tab.Id), "security");
                builder.AddAttribute(6, nameof(Tab.Label), "Security");
                builder.AddAttribute(7, nameof(Tab.ChildContent), (RenderFragment)(child =>
                    child.AddContent(0, "Security content")));
                builder.CloseComponent();
            }));

        IReadOnlyList<IElement> panels = component.FindAll("[role=tabpanel]");
        Assert.AreEqual(2, panels.Count);
        Assert.IsFalse(panels[0].HasAttribute("hidden"));
        Assert.IsTrue(panels[1].HasAttribute("hidden"));
        component.Find("[data-counter]").Click();
        component.FindAll("[role=tab]")[1].Click();
        Assert.IsTrue(component.FindAll("[role=tabpanel]")[0].HasAttribute("hidden"));
        component.FindAll("[role=tab]")[0].Click();
        Assert.AreEqual("1", component.Find("[data-counter]").TextContent);
    }

    [TestMethod]
    public void SelectionCanBeChangedByTheConsumerWithoutNotifyingIt()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedId, "profile")
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters.Add(tabs => tabs.SelectedId, "security"));

        Assert.AreEqual("true", component.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        Assert.AreEqual(0, changes.Count);
        component.FindAll("[role=tab]")[0].Click();
        CollectionAssert.AreEqual(new[] { "profile" }, changes);
    }

    [TestMethod]
    public void ClearingAnExternalSelectionReturnsToTheFirstEnabledTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedId, "security")
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters.Add(tabs => tabs.SelectedId, null));

        Assert.AreEqual("true", component.FindAll("[role=tab]")[0].GetAttribute("aria-selected"));
        Assert.AreEqual(0, changes.Count);
    }

    [TestMethod]
    public async Task DisablingTheSelectedTabSelectsTheNextEnabledTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, TwoTabs(disableProfile: true)));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        Assert.AreEqual("true", component.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        CollectionAssert.AreEqual(new[] { "security" }, changes);
    }

    [TestMethod]
    public async Task RemovingTheSelectedTabSelectsTheFirstRemainingEnabledTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, OneTab()));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        Assert.AreEqual("true", component.Find("[role=tab]").GetAttribute("aria-selected"));
        CollectionAssert.AreEqual(new[] { "security" }, changes);
    }

    [TestMethod]
    public void TabsExposeConnectedAccessibleNamesAndSelectedState()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs()));

        Assert.AreEqual("Sections", component.Find("[role=tablist]").GetAttribute("aria-label"));
        IReadOnlyList<IElement> buttons = component.FindAll("[role=tab]");
        IReadOnlyList<IElement> panels = component.FindAll("[role=tabpanel]");
        Assert.AreEqual("true", buttons[0].GetAttribute("aria-selected"));
        Assert.AreEqual("false", buttons[1].GetAttribute("aria-selected"));
        Assert.AreEqual("0", buttons[0].GetAttribute("tabindex"));
        Assert.AreEqual("-1", buttons[1].GetAttribute("tabindex"));
        for (int index = 0; index < 2; index++)
        {
            Assert.AreEqual(panels[index].Id, buttons[index].GetAttribute("aria-controls"));
            Assert.AreEqual(buttons[index].Id, panels[index].GetAttribute("aria-labelledby"));
        }
    }

    [TestMethod]
    public void InvalidExplicitSelectionIsReported()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        InvalidOperationException error = Assert.ThrowsExactly<InvalidOperationException>(() => context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedId, "missing")));
        StringAssert.Contains(error.Message, "missing");
    }

    [TestMethod]
    public async Task ReorderingKeyedTabsReordersTheirButtons()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs()));

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, ReversedTabs()));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        CollectionAssert.AreEqual(new[] { "Security", "Profile" },
            component.FindAll("[role=tab]").Select(tab => tab.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public async Task RemovingSelectionAndReorderingUsesTheNewFirstTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, OrderedTabs("a", "b", "c"))
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));
        component.FindAll("[role=tab]")[1].Click();

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, OrderedTabs("c", "a")));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        CollectionAssert.AreEqual(new[] { "b", "c" }, changes);
        Assert.AreEqual("c", component.Find("[role=tab][aria-selected=true]").TextContent.Trim());
    }

    [TestMethod]
    public async Task ClearingSelectionWhileReorderingUsesTheNewFirstTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, OrderedTabs("a", "b", "c"))
            .Add(tabs => tabs.SelectedId, "b")
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters
            .Add(tabs => tabs.SelectedId, null)
            .Add(tabs => tabs.ChildContent, OrderedTabs("c", "a", "b")));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        Assert.AreEqual("c", component.Find("[role=tab][aria-selected=true]").TextContent.Trim());
        Assert.AreEqual(0, changes.Count);
    }

    [TestMethod]
    public async Task InsertingATabPreservesSelectionAndUsesTheNewOrder()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, OrderedTabs("a", "b")));
        component.FindAll("[role=tab]")[1].Click();

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, OrderedTabs("c", "a", "b")));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        CollectionAssert.AreEqual(new[] { "c", "a", "b" }, component.FindAll("[role=tab]").Select(tab => tab.TextContent.Trim()).ToArray());
        Assert.AreEqual("b", component.Find("[role=tab][aria-selected=true]").TextContent.Trim());
    }

    private static RenderFragment OrderedTabs(params string[] ids) => builder =>
    {
        foreach (string id in ids)
        {
            builder.OpenComponent<Tab>(0);
            builder.SetKey(id);
            builder.AddAttribute(1, nameof(Tab.Id), id);
            builder.AddAttribute(2, nameof(Tab.Label), id);
            builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, id)));
            builder.CloseComponent();
        }
    };

    [TestMethod]
    public void DisposingTheGroupDoesNotNotifySelectionChanges()
    {
        var changes = new List<string?>();
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        context.Dispose();

        Assert.AreEqual(0, changes.Count);
    }

    [TestMethod]
    public void NoEnabledTabsMeansNoSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, DisabledTab()));

        IElement tab = component.Find("[role=tab]");
        Assert.AreEqual("false", tab.GetAttribute("aria-selected"));
        Assert.IsTrue(tab.HasAttribute("disabled"));
        Assert.IsTrue(component.Find("[role=tabpanel]").HasAttribute("hidden"));
    }

    [TestMethod]
    public async Task ReplacingTheSelectedTabIdSelectsAnAvailableTab()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, SingleTab("original"))
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, SingleTab("replacement")));
        string[] panelIds = component.FindAll("[role=tabpanel]").Select(panel => panel.Id!).ToArray();
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder(panelIds));

        Assert.AreEqual("true", component.Find("[role=tab]").GetAttribute("aria-selected"));
        CollectionAssert.AreEqual(new[] { "replacement" }, changes);
    }

    [TestMethod]
    public void ClickingTheSelectedTabDoesNotRaiseAChange()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string?>();
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, TwoTabs())
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value)));

        component.Find("[role=tab]").Click();

        Assert.AreEqual(0, changes.Count);
    }

    [TestMethod]
    public void ExplicitlySelectingADisabledTabIsRejected()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        InvalidOperationException error = Assert.ThrowsExactly<InvalidOperationException>(() => context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, DisabledTab())
            .Add(tabs => tabs.SelectedId, "disabled")));
        StringAssert.Contains(error.Message, "disabled");
    }

    [TestMethod]
    public void DuplicateIdsAreRejected()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        InvalidOperationException error = Assert.ThrowsExactly<InvalidOperationException>(() => context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, DuplicateTabs())));
        StringAssert.Contains(error.Message, "same");
    }

    [TestMethod]
    public void EmptyGroupHasNoSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Tabs> component = context.Render<Tabs>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, _ => { }));

        Assert.AreEqual(0, component.FindAll("[role=tab]").Count);
        Assert.AreEqual(0, component.FindAll("[role=tabpanel]").Count);
    }

    [TestMethod]
    public void SeparateGroupsWithMatchingTabIdsRemainIndependent()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<TwoGroups> host = context.Render<TwoGroups>();
        IReadOnlyList<IElement> groups = host.FindAll("[role=tablist]");
        IHtmlCollection<IElement> firstButtons = groups[0].QuerySelectorAll("[role=tab]");
        IHtmlCollection<IElement> secondButtons = groups[1].QuerySelectorAll("[role=tab]");

        Assert.AreNotEqual(firstButtons[0].Id, secondButtons[0].Id);
        firstButtons[1].Click();
        groups = host.FindAll("[role=tablist]");
        Assert.AreEqual("true", groups[0].QuerySelectorAll("[role=tab]")[1].GetAttribute("aria-selected"));
        Assert.AreEqual("true", groups[1].QuerySelectorAll("[role=tab]")[0].GetAttribute("aria-selected"));
    }

    public sealed class TwoGroups : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Tabs>(0);
            builder.AddAttribute(1, nameof(Tabs.Label), "First group");
            builder.AddAttribute(2, nameof(Tabs.ChildContent), TwoTabs());
            builder.CloseComponent();
            builder.OpenComponent<Tabs>(3);
            builder.AddAttribute(4, nameof(Tabs.Label), "Second group");
            builder.AddAttribute(5, nameof(Tabs.ChildContent), TwoTabs());
            builder.CloseComponent();
        }
    }

    private static RenderFragment DuplicateTabs() => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.AddAttribute(1, nameof(Tab.Id), "same");
        builder.AddAttribute(2, nameof(Tab.Label), "First");
        builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "First")));
        builder.CloseComponent();
        builder.OpenComponent<Tab>(4);
        builder.AddAttribute(5, nameof(Tab.Id), "same");
        builder.AddAttribute(6, nameof(Tab.Label), "Second");
        builder.AddAttribute(7, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Second")));
        builder.CloseComponent();
    };

    private static RenderFragment SingleTab(string id) => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.AddAttribute(1, nameof(Tab.Id), id);
        builder.AddAttribute(2, nameof(Tab.Label), "Only");
        builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Content")));
        builder.CloseComponent();
    };

    private static RenderFragment DisabledTab() => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.AddAttribute(1, nameof(Tab.Id), "disabled");
        builder.AddAttribute(2, nameof(Tab.Label), "Disabled");
        builder.AddAttribute(3, nameof(Tab.IsDisabled), true);
        builder.AddAttribute(4, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Content")));
        builder.CloseComponent();
    };

    private static RenderFragment ReversedTabs() => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.SetKey("security");
        builder.AddAttribute(1, nameof(Tab.Id), "security");
        builder.AddAttribute(2, nameof(Tab.Label), "Security");
        builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Security")));
        builder.CloseComponent();
        builder.OpenComponent<Tab>(5);
        builder.SetKey("profile");
        builder.AddAttribute(6, nameof(Tab.Id), "profile");
        builder.AddAttribute(7, nameof(Tab.Label), "Profile");
        builder.AddAttribute(8, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Profile")));
        builder.CloseComponent();
    };

    private static RenderFragment OneTab() => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.SetKey("security");
        builder.AddAttribute(1, nameof(Tab.Id), "security");
        builder.AddAttribute(2, nameof(Tab.Label), "Security");
        builder.AddAttribute(3, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Security")));
        builder.CloseComponent();
    };

    private static RenderFragment TwoTabs(bool disableProfile = false) => builder =>
    {
        builder.OpenComponent<Tab>(0);
        builder.SetKey("profile");
        builder.AddAttribute(1, nameof(Tab.Id), "profile");
        builder.AddAttribute(2, nameof(Tab.Label), "Profile");
        builder.AddAttribute(3, nameof(Tab.IsDisabled), disableProfile);
        builder.AddAttribute(4, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Profile")));
        builder.CloseComponent();
        builder.OpenComponent<Tab>(5);
        builder.SetKey("security");
        builder.AddAttribute(6, nameof(Tab.Id), "security");
        builder.AddAttribute(7, nameof(Tab.Label), "Security");
        builder.AddAttribute(8, nameof(Tab.ChildContent), (RenderFragment)(child => child.AddContent(0, "Security")));
        builder.CloseComponent();
    };

    public sealed class Counter : ComponentBase
    {
        private int _count;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "data-counter", "");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, () => _count++));
            builder.AddContent(3, _count);
            builder.CloseElement();
        }
    }
}