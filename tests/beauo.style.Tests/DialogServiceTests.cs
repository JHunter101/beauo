using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DialogServiceTests
{
    [TestMethod]
    public void ShowRendersCustomDialogAndCloseButtonDismissesIt()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDialogs();
        var service = context.Services.GetRequiredService<DialogService>();
        var host = context.Render<DialogHost>();

        service.Show<ExampleDialog>();

        host.WaitForAssertion(() => Assert.AreEqual("Profile", host.Find("h2").TextContent));
        Assert.AreEqual("Details", host.Find(".dialog-body").TextContent);
        host.Find("button.dialog-close").Click();
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void NestedDialogsCloseIndependentlyAndServiceClosesTopmost()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDialogs();
        var service = context.Services.GetRequiredService<DialogService>();
        var host = context.Render<DialogHost>();

        service.Show<ExampleDialog>();
        service.Show<ExampleDialog>();
        host.WaitForAssertion(() => Assert.AreEqual(2, host.FindAll("dialog").Count));
        host.FindAll("button.dialog-close")[0].Click();
        host.WaitForAssertion(() => Assert.AreEqual(1, host.FindAll("dialog").Count));
        service.Close();
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void ShowOpensModalWithAccessibleDescriptionAndEscapeDismissesIt()
    {
        using var context = new BunitContext();
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/dialog.js");
        module.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDialogs();
        var service = context.Services.GetRequiredService<DialogService>();
        var host = context.Render<DialogHost>();

        service.Show<ExampleDialog>();

        host.WaitForAssertion(() => Assert.IsTrue(module.Invocations.Any(call =>
            call.Identifier == "setOpen" && Equals(call.Arguments[1], true))));
        var dialog = host.Find("dialog");
        Assert.AreEqual(host.Find(".dialog-body").Id, dialog.GetAttribute("aria-describedby"));
        Assert.AreEqual(host.Find("h2").Id, dialog.GetAttribute("aria-labelledby"));
        dialog.TriggerEvent("oncancel", EventArgs.Empty);
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void DialogAndDrawerServicesHaveIndependentState()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDialogs();
        context.Services.AddBeauoDrawers();
        var dialogs = context.Services.GetRequiredService<DialogService>();
        var drawers = context.Services.GetRequiredService<DrawerService>();
        var dialogHost = context.Render<DialogHost>();
        var drawerHost = context.Render<DrawerHost>();

        dialogs.Show<ExampleDialog>();
        drawers.Show<DrawerServiceTests.ExampleDrawer>();
        dialogHost.WaitForAssertion(() => Assert.AreEqual(1, dialogHost.FindAll("dialog").Count));
        drawerHost.WaitForAssertion(() => Assert.AreEqual(1, drawerHost.FindAll("dialog").Count));
        dialogs.Close();
        dialogHost.WaitForAssertion(() => Assert.AreEqual(0, dialogHost.FindAll("dialog").Count));
        Assert.AreEqual(1, drawerHost.FindAll("dialog").Count);
    }

    [TestMethod]
    public void RegistrationIsScopedAndIdempotent()
    {
        var services = new ServiceCollection();
        services.AddBeauoDialogs();
        services.AddBeauoDialogs();
        using var provider = services.BuildServiceProvider();
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        Assert.AreEqual(1, first.ServiceProvider.GetServices<DialogService>().Count());
        Assert.AreSame(first.ServiceProvider.GetRequiredService<DialogService>(), first.ServiceProvider.GetRequiredService<DialogService>());
        Assert.AreNotSame(first.ServiceProvider.GetRequiredService<DialogService>(), second.ServiceProvider.GetRequiredService<DialogService>());
    }

    public sealed class ExampleDialog : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Dialog>(0);
            builder.AddAttribute(1, nameof(Dialog.Title), "Profile");
            builder.AddAttribute(2, nameof(Dialog.ChildContent), (RenderFragment)(content => content.AddContent(0, "Details")));
            builder.CloseComponent();
        }
    }
}
