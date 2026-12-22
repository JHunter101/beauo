using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beauo.Components.Feedback;

public static class DrawerServiceExtensions
{
    public static IServiceCollection AddBeauoDrawers(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<DrawerService>();
        return services;
    }
}
