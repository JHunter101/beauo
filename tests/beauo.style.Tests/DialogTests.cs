using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DialogTests
{
    [TestMethod]
    public void DialogRendersTitleBodyAndFooterAndCloseReportsClosed()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool open = true;
        IRenderedComponent<Dialog> component = context.Render<Dialog>(parameters => parameters
            .Add(x => x.Open, open)
            .Add(x => x.Title, "Profile")
            .Add(x => x.OpenChanged, value => open = value)
            .Add(x => x.ChildContent, builder => builder.AddMarkupContent(0, "<p>Profile details</p>"))
            .Add(x => x.FooterContent, builder => builder.AddMarkupContent(0, "<button type=\"button\">Save</button>")));

        Assert.IsNotNull(component.Find("dialog[open]"));
        Assert.AreEqual("Profile", component.Find("h2").TextContent);
        StringAssert.Contains(component.Find(".dialog-body").TextContent, "Profile details");
        Assert.AreEqual("Save", component.Find(".dialog-footer button").TextContent);

        component.Find("button.dialog-close").Click();
        Assert.IsFalse(open);
    }

    [TestMethod]
    public void AlertDialogSeparatesCancelAndConfirmActions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        int cancelCount = 0;
        int confirmCount = 0;
        IRenderedComponent<AlertDialog> component = context.Render<AlertDialog>(parameters => parameters
            .Add(x => x.Open, true)
            .Add(x => x.Title, "Delete project?")
            .Add(x => x.Description, "This action cannot be undone.")
            .Add(x => x.ConfirmText, "Delete")
            .Add(x => x.IsDestructive, true)
            .Add(x => x.OnCancel, EventCallback.Factory.Create(this, () => cancelCount++))
            .Add(x => x.OnConfirm, EventCallback.Factory.Create(this, () => confirmCount++)));

        Assert.AreEqual("alertdialog", component.Find("dialog").GetAttribute("role"));
        StringAssert.Contains(component.Find(".dialog-body").TextContent, "This action cannot be undone.");

        component.FindAll("button").Single(button => button.TextContent.Trim() == "Cancel").Click();
        Assert.AreEqual(1, cancelCount);
        Assert.AreEqual(0, confirmCount);

        component.FindAll("button").Single(button => button.TextContent.Trim() == "Delete").Click();
        Assert.AreEqual(1, confirmCount);
    }

    [TestMethod]
    public void DrawerUsesRequestedPlacementAndCloseReportsClosed()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        bool open = true;
        IRenderedComponent<Drawer> component = context.Render<Drawer>(parameters => parameters
            .Add(x => x.Open, open)
            .Add(x => x.Title, "Filters")
            .Add(x => x.Placement, DrawerPlacement.Left)
            .Add(x => x.OpenChanged, value => open = value)
            .Add(x => x.ChildContent, builder => builder.AddMarkupContent(0, "<p>Filter options</p>")));

        Assert.IsNotNull(component.Find("dialog.drawer.left[open]"));
        StringAssert.Contains(component.Find(".drawer-body").TextContent, "Filter options");

        component.Find("button.dialog-close").Click();
        Assert.IsFalse(open);
    }
}