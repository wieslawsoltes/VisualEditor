using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.ResponsiveLayout.Services;

namespace VisualEditor.ResponsiveLayout.DependencyInjection;

public static class ResponsiveServiceCollectionExtensions
{
    public static IServiceCollection AddResponsiveLayout(this IServiceCollection services)
    {
        services.TryAddSingleton<BreakpointManager>();
        services.TryAddSingleton<DevicePreviewService>();
        services.TryAddSingleton<LayoutSuggestionService>();
        return services;
    }
}
