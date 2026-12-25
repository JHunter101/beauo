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

        Assert.IsNotNull(component.Find("dialog"));
        Assert.AreEqual("dialog", component.Find("dialog").GetAttribute("role"));
        Assert.AreEqual("Profile", component.Find("h2").TextContent);
        StringAssert.Contains(component.Find(".dialog-body").TextContent, "Profile details");
        Assert.AreEqual("Save", component.Find(".dialog-footer button").TextContent);

        component.Find("button.dialog-close").Click();
        Assert.IsFalse(open);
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

        Assert.IsNotNull(component.Find("dialog.drawer.left"));
        StringAssert.Contains(component.Find(".drawer-body").TextContent, "Filter options");

        component.Find("button.dialog-close").Click();
        Assert.IsFalse(open);
    }

    [TestMethod]
    public void ReopeningDrawerRequestsFreshEntryTransition()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/dialog.js");
        module.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Drawer> component = context.Render<Drawer>(parameters => parameters
            .Add(x => x.Open, true));

        component.Render(parameters => parameters.Add(x => x.Open, false));
        component.Render(parameters => parameters.Add(x => x.Open, true));

        var calls = module.Invocations.Where(call => call.Identifier == "setOpen").ToArray();
        Assert.AreEqual(3, calls.Length);
        CollectionAssert.AreEqual(new object[] { true, false, true }, calls.Select(call => call.Arguments[1]).ToArray());
        Assert.IsTrue(calls.All(call => Equals(call.Arguments[2], true)));
    }
}
