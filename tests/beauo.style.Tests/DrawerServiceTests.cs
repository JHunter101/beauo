using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DrawerServiceTests
{
    [TestMethod]
    public void ShowPassesParametersAndCloseButtonDismissesDrawer()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDrawers();
        var service = context.Services.GetRequiredService<DrawerService>();
        var host = context.Render<DrawerHost>();

        service.Show<ExampleDrawer>(new Dictionary<string, object> { [nameof(ExampleDrawer.Placement)] = DrawerPlacement.Left });

        host.WaitForAssertion(() => Assert.AreEqual("Filters", host.Find("dialog.drawer.left h2").TextContent));
        host.Find("button.dialog-close").Click();
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void NativeCloseDismissesOnlyItsDrawer()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoDrawers();
        var service = context.Services.GetRequiredService<DrawerService>();
        var host = context.Render<DrawerHost>();
        service.Show<ExampleDrawer>();
        service.Show<ExampleDrawer>();
        host.WaitForAssertion(() => Assert.AreEqual(2, host.FindAll("dialog").Count));

        host.FindAll("dialog")[0].TriggerEvent("onclose", EventArgs.Empty);
        host.WaitForAssertion(() => Assert.AreEqual(1, host.FindAll("dialog").Count));
        service.Close();
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void ServiceCloseKeepsDrawerMountedUntilExitTransitionCompletes()
    {
        using var context = new BunitContext();
        var module = context.JSInterop.SetupModule("./_content/beauo.style/dialog.js");
        module.Mode = JSRuntimeMode.Loose;
        var transition = module.SetupVoid("waitForClose", _ => true);
        context.Services.AddBeauoDrawers();
        var service = context.Services.GetRequiredService<DrawerService>();
        var host = context.Render<DrawerHost>();
        service.Show<ExampleDrawer>();
        host.WaitForAssertion(() => Assert.AreEqual(1, host.FindAll("dialog").Count));

        service.Close();

        host.WaitForAssertion(() => Assert.IsTrue(module.Invocations.Any(call => call.Identifier == "waitForClose")));
        Assert.AreEqual(1, host.FindAll("dialog").Count);
        transition.SetVoidResult();
        host.WaitForAssertion(() => Assert.AreEqual(0, host.FindAll("dialog").Count));
    }

    [TestMethod]
    public void RegistrationIsScopedAndIdempotent()
    {
        var services = new ServiceCollection();
        services.AddBeauoDrawers();
        services.AddBeauoDrawers();
        using var provider = services.BuildServiceProvider();
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        Assert.AreEqual(1, first.ServiceProvider.GetServices<DrawerService>().Count());
        Assert.AreNotSame(first.ServiceProvider.GetRequiredService<DrawerService>(), second.ServiceProvider.GetRequiredService<DrawerService>());
    }

    public sealed class ExampleDrawer : ComponentBase
    {
        [Parameter] public DrawerPlacement Placement { get; set; } = DrawerPlacement.Right;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Drawer>(0);
            builder.AddAttribute(1, nameof(Drawer.Title), "Filters");
            builder.AddAttribute(2, nameof(Drawer.Placement), Placement);
            builder.CloseComponent();
        }
    }
}
