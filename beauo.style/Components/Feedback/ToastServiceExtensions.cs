using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beauo.Components.Feedback;

public static class ToastServiceExtensions
{
    public static IServiceCollection AddBeauoToasts(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<ToastService>();
        return services;
    }
}