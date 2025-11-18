using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.PropertyGrid.Services;

namespace VisualEditor.PropertyGrid.DependencyInjection;

public static class PropertyGridServiceCollectionExtensions
{
    public static IServiceCollection AddPropertyGrid(this IServiceCollection services)
    {
        services.TryAddSingleton<PropertyEditorResolver>();
        services.TryAddSingleton<PropertyGridService>();
        return services;
    }
}
