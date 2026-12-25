using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beauo.Components.Feedback;

public static class DialogServiceExtensions
{
    public static IServiceCollection AddBeauoDialogs(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<DialogService>();
        return services;
    }
}
