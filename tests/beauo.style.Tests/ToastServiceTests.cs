using Beauo.Components.Feedback;
using Microsoft.Extensions.DependencyInjection;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ToastServiceTests
{
    [TestMethod]
    public void ShowAndDismissNotifyAndPreserveOrder()
    {
        var service = new ToastService();
        int changes = 0;
        service.Changed += () => changes++;

        Guid first = service.Show("Saved", ToastSeverity.Success);
        Guid second = service.Show("Failed", ToastSeverity.Error, TimeSpan.FromSeconds(5));

        Assert.AreEqual(2, service.Notifications.Count);
        Assert.AreEqual(first, service.Notifications[0].Id);
        Assert.AreEqual(second, service.Notifications[1].Id);
        Assert.IsTrue(service.Dismiss(first));
        Assert.IsFalse(service.Dismiss(first));
        Assert.AreEqual(second, service.Notifications[0].Id);
        Assert.AreEqual(3, changes);
    }

    [TestMethod]
    public void ShowRejectsInvalidInput()
    {
        var service = new ToastService();
        Assert.ThrowsExactly<ArgumentException>(() => service.Show(" "));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => service.Show("Bad", duration: TimeSpan.Zero));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => service.Show("Bad", (ToastSeverity)99));
        Assert.AreEqual(0, service.Notifications.Count);
    }

    [TestMethod]
    public void RegistrationIsScopedAndDoesNotDuplicateServices()
    {
        var services = new ServiceCollection();
        services.AddBeauoToasts();
        services.AddBeauoToasts();
        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope first = provider.CreateScope();
        using IServiceScope second = provider.CreateScope();
        ToastService toast = first.ServiceProvider.GetRequiredService<ToastService>();
        toast.Show("One");
        Assert.AreEqual(1, first.ServiceProvider.GetServices<ToastService>().Count());
        Assert.AreSame(toast, first.ServiceProvider.GetRequiredService<ToastService>());
        Assert.AreEqual(0, second.ServiceProvider.GetRequiredService<ToastService>().Notifications.Count);
    }
}