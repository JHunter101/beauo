using System.Reflection;
using AngleSharp.Dom;
using Beauo.Components;
using Beauo.Components.Feedback;
using Beauo.Components.Layout;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Web.Client;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ResizablePanelGroupTests
{
    [TestMethod]
    public void RendersEqualPanelsWhenInitialSizesAreOmitted()
    {
        using var context = new BunitContext();
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, CreatePanels(2, null));

        IReadOnlyList<IElement> panels = group.FindAll("[data-resizable-panel]");
        Assert.AreEqual(2, panels.Count);
        StringAssert.Contains(panels[0].GetAttribute("style")!, "50%");
        StringAssert.Contains(panels[1].GetAttribute("style")!, "50%");
    }

    [TestMethod]
    public void RendersExplicitHorizontalAndVerticalPanelSizes()
    {
        using var context = new BunitContext();
        IRenderedComponent<ResizablePanelGroup> horizontal = RenderGroup(context, CreatePanels(2, [30, 70]));
        IRenderedComponent<ResizablePanelGroup> vertical = RenderGroup(context, CreatePanels(2, [40, 60]), "Vertical");

        Assert.IsTrue(horizontal.Find("[data-resizable-group]").ClassList.Contains("horizontal"));
        StringAssert.Contains(horizontal.FindAll("[data-resizable-panel]")[0].GetAttribute("style")!, "30%");
        Assert.IsTrue(vertical.Find("[data-resizable-group]").ClassList.Contains("vertical"));
        StringAssert.Contains(vertical.FindAll("[data-resizable-panel]")[1].GetAttribute("style")!, "60%");
    }

    [TestMethod]
    public void NestedGroupsResizeIndependentlyWithKeyboard()
    {
        using var context = new BunitContext();
        RenderFragment inner = builder =>
        {
            builder.OpenComponent<ResizablePanelGroup>(0);
            builder.AddAttribute(1, "Label", "Inner workspace");
            builder.AddAttribute(2, "Direction", ResizablePanelDirection.Vertical);
            builder.AddAttribute(3, "ChildContent", CreatePanels(2, [65, 35]));
            builder.CloseComponent();
        };
        RenderFragment outer = builder =>
        {
            builder.OpenComponent<ResizablePanel>(0);
            builder.AddAttribute(1, "InitialSize", 35d);
            builder.AddAttribute(2, "ChildContent", Text("Files"));
            builder.CloseComponent();
            builder.OpenComponent<ResizableHandle>(3);
            builder.AddAttribute(4, "Label", "Outer handle");
            builder.CloseComponent();
            builder.OpenComponent<ResizablePanel>(5);
            builder.AddAttribute(6, "InitialSize", 65d);
            builder.AddAttribute(7, "ChildContent", inner);
            builder.CloseComponent();
        };
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, outer);
        IElement outerHandle = group.Find("[aria-label='Outer handle']");
        IElement innerHandle = group.Find("[aria-label='Resize panels']");
        Assert.AreEqual("vertical", outerHandle.GetAttribute("aria-orientation"));
        Assert.AreEqual("horizontal", innerHandle.GetAttribute("aria-orientation"));

        innerHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.AreEqual("35", outerHandle.GetAttribute("aria-valuenow"));
        Assert.AreEqual("66", innerHandle.GetAttribute("aria-valuenow"));

        outerHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowRight" });
        Assert.AreEqual("36", outerHandle.GetAttribute("aria-valuenow"));
        Assert.AreEqual("66", innerHandle.GetAttribute("aria-valuenow"));
    }

    [TestMethod]
    public void DocumentationShowsStackedAndMixedExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/resizable-panel-group");
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.IsNotNull(app.Find("#resizable-panel-group-mixed")));

        IElement stacked = app.Find("#resizable-panel-group-stacked [data-resizable-group]");
        Assert.IsTrue(stacked.ClassList.Contains("vertical"));
        Assert.IsNotNull(stacked.ParentElement!.GetAttribute("style"));
        IElement outerHandle = app.Find("#resizable-panel-group-mixed [aria-label='Resize files and workspace']");
        IElement innerHandle = app.Find("#resizable-panel-group-mixed [aria-label='Resize editor and console']");
        innerHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.AreEqual("35", outerHandle.GetAttribute("aria-valuenow"));
        Assert.AreEqual("66", innerHandle.GetAttribute("aria-valuenow"));
        outerHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowRight" });
        Assert.AreEqual("36", outerHandle.GetAttribute("aria-valuenow"));
        Assert.AreEqual("66", innerHandle.GetAttribute("aria-valuenow"));
    }

    [TestMethod]
    public void ControlledSizesReflectParentUpdates()
    {
        using var context = new BunitContext();
        RenderFragment content = CreatePanels(2, [50, 50]);
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, content, sizes: [50, 50]);

        group.Render(parameters => parameters
            .Add(component => component.Label, "Workspace")
            .Add(component => component.ChildContent, content)
            .Add(component => component.Sizes, new[] { 65d, 35d }));

        AssertPanelSizes(group, [65, 35]);
    }

    [TestMethod]
    public void RejectsPartialOrUnbalancedInitialSizes()
    {
        using var context = new BunitContext();

        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [40, null])));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [40, 50])));
    }

    [TestMethod]
    public void RejectsInvalidPanelBoundsAndImpossibleGroupConstraints()
    {
        using var context = new BunitContext();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            RenderGroup(context, CreatePanels(2, [50, 50], [(60, 40), (0, 100)])));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [50, 50], [(60, 100), (50, 100)])));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [50, 50], [(0, 40), (0, 50)])));
    }

    [TestMethod]
    public void RejectsInvalidControlledSizes()
    {
        using var context = new BunitContext();

        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, null), sizes: [100]));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, null), sizes: [40, 50]));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, null, [(20, 80), (20, 80)]), sizes: [10, 90]));
    }

    [TestMethod]
    public void RejectsInvalidPanelHandleOrder()
    {
        using var context = new BunitContext();

        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [50, 50], includeHandles: false)));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            RenderGroup(context, CreatePanels(2, [50, 50], handleFirst: true)));
    }

    [TestMethod]
    public void HandlesExposeSeparatorNamesRangesAndAdjacentControls()
    {
        using var context = new BunitContext();
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, CreatePanels(2, [40, 60], [(20, 80), (20, 80)]));

        IElement handle = group.Find("[data-resizable-handle]");
        Assert.AreEqual("group", group.Find("[data-resizable-group]").GetAttribute("role"));
        Assert.AreEqual("Workspace", group.Find("[data-resizable-group]").GetAttribute("aria-label"));
        Assert.AreEqual("separator", handle.GetAttribute("role"));
        Assert.AreEqual("Resize panels", handle.GetAttribute("aria-label"));
        Assert.AreEqual("0", handle.GetAttribute("tabindex"));
        Assert.AreEqual("vertical", handle.GetAttribute("aria-orientation"));
        Assert.AreEqual("20", handle.GetAttribute("aria-valuemin"));
        Assert.AreEqual("80", handle.GetAttribute("aria-valuemax"));
        Assert.AreEqual("40", handle.GetAttribute("aria-valuenow"));

        string[] controlledIds = handle.GetAttribute("aria-controls")!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.AreEqual(2, controlledIds.Length);
        foreach (string id in controlledIds)
        {
            Assert.AreEqual(1, group.FindAll($"[id='{id}']").Count);
        }
    }

    [TestMethod]
    public void ArrowKeysResizeOnTheDeclaredAxisAndRespectBounds()
    {
        using var context = new BunitContext();
        IRenderedComponent<ResizablePanelGroup> horizontal = RenderGroup(context, CreatePanels(3, [40, 30, 30], [(40, 50), (20, 50), (20, 40)]));
        IElement firstHandle = horizontal.Find("[data-resizable-handle]");

        firstHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowLeft" });
        AssertPanelSizes(horizontal, [40, 30, 30]);
        firstHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowUp" });
        AssertPanelSizes(horizontal, [40, 30, 30]);
        firstHandle.TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowRight" });
        AssertPanelSizes(horizontal, [41, 29, 30]);

        IRenderedComponent<ResizablePanelGroup> vertical = RenderGroup(context, CreatePanels(2, [50, 50]), "Vertical");
        vertical.Find("[data-resizable-handle]").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowUp" });
        AssertPanelSizes(vertical, [49, 51]);
    }

    [TestMethod]
    public void PageKeysUseTheLargerResizeStep()
    {
        using var context = new BunitContext();
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, CreatePanels(2, [30, 70]));

        group.Find("[data-resizable-handle]").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "PageDown" });
        AssertPanelSizes(group, [40, 60]);

        group.Find("[data-resizable-handle]").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "Home" });
        AssertPanelSizes(group, [0, 100]);
        group.Find("[data-resizable-handle]").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "End" });
        AssertPanelSizes(group, [100, 0]);
    }

    [TestMethod]
    public void SizesChangedReportsKeyboardResizing()
    {
        using var context = new BunitContext();
        var changes = new List<IReadOnlyList<double>>();
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, CreatePanels(2, [30, 70]), sizesChanged: changes.Add);

        group.Find("[data-resizable-handle]").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "ArrowRight" });

        Assert.AreEqual(1, changes.Count);
        CollectionAssert.AreEqual(new[] { 31d, 69d }, changes[0].ToArray());
    }

    [TestMethod]
    public async Task PointerResizeClampsAndReportsSizes()
    {
        using var context = new BunitContext();
        var changes = new List<IReadOnlyList<double>>();
        IRenderedComponent<ResizablePanelGroup> group = RenderGroup(context, CreatePanels(3, [30, 40, 30], [(20, 35), (30, 50), (20, 40)]), sizesChanged: changes.Add);
        MethodInfo? resize = typeof(ResizablePanelGroup).GetMethod("ResizeFromPointer");
        Assert.IsNotNull(resize, "ResizablePanelGroup must expose the pointer callback.");

        var operation = (Task)resize!.Invoke(group.Instance, [0, 20d])!;
        await group.InvokeAsync(() => operation);

        AssertPanelSizes(group, [35, 35, 30]);
        CollectionAssert.AreEqual(new[] { 35d, 35d, 30d }, changes.Single().ToArray());
    }

    [TestMethod]
    public async Task PointerModuleAttachesAndDisposes()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/resizable-panel-group.js");
        BunitJSModuleInterop controller = module.SetupModule("attach");
        controller.SetupVoid("dispose");
        RenderGroup(context, CreatePanels(2, [50, 50]));

        Assert.AreEqual(1, module.Invocations.Count(invocation => invocation.Identifier == "attach"));
        await context.DisposeComponentsAsync();

        Assert.AreEqual(1, module.Invocations.Count(invocation => invocation.Identifier == "dispose"));
    }

    private static IRenderedComponent<ResizablePanelGroup> RenderGroup(
        BunitContext context,
        RenderFragment childContent,
        string? direction = null,
        IReadOnlyList<double>? sizes = null,
        Action<IReadOnlyList<double>>? sizesChanged = null)
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        return context.Render<ResizablePanelGroup>(component =>
        {
            component
                .Add(value => value.Label, "Workspace")
                .Add(value => value.ChildContent, childContent);
            if (direction is not null)
            {
                component.Add(value => value.Direction, Enum.Parse<ResizablePanelDirection>(direction));
            }

            if (sizes is not null)
            {
                component.Add(value => value.Sizes, sizes);
            }

            if (sizesChanged is not null)
            {
                component.Add(value => value.SizesChanged, EventCallback.Factory.Create(context, sizesChanged));
            }
        });
    }

    private static RenderFragment CreatePanels(
        int count,
        double?[]? initialSizes,
        (double Min, double Max)[]? bounds = null,
        bool includeHandles = true,
        bool handleFirst = false) => builder =>
    {
        int sequence = 0;

        if (handleFirst)
        {
            AddHandle(builder, ref sequence);
        }

        for (int index = 0; index < count; index++)
        {
            builder.OpenComponent<ResizablePanel>(sequence++);
            if (initialSizes?[index] is double initialSize)
            {
                builder.AddAttribute(sequence++, "InitialSize", initialSize);
            }

            if (bounds is not null)
            {
                builder.AddAttribute(sequence++, "MinSize", bounds[index].Min);
                builder.AddAttribute(sequence++, "MaxSize", bounds[index].Max);
            }

            builder.AddAttribute(sequence++, "ChildContent", Text($"Panel {index + 1}"));
            builder.CloseComponent();

            if (includeHandles && index < count - 1)
            {
                AddHandle(builder, ref sequence);
            }
        }
    };

    private static void AddHandle(RenderTreeBuilder builder, ref int sequence)
    {
        builder.OpenComponent<ResizableHandle>(sequence++);
        builder.AddAttribute(sequence++, "Label", "Resize panels");
        builder.CloseComponent();
    }

    private static void AssertPanelSizes(IRenderedComponent<ResizablePanelGroup> group, IReadOnlyList<double> sizes)
    {
        IReadOnlyList<IElement> panels = group.FindAll("[data-resizable-panel]");
        Assert.AreEqual(sizes.Count, panels.Count);
        for (int index = 0; index < sizes.Count; index++)
        {
            StringAssert.Contains(panels[index].GetAttribute("style")!, $"{sizes[index]}%");
        }
    }

    private static RenderFragment Text(string text) => builder => builder.AddContent(0, text);
}