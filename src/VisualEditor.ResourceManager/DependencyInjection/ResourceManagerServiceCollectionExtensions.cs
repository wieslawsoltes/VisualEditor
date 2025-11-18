using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.ResourceManager.DragDrop;
using VisualEditor.ResourceManager.Services;

namespace VisualEditor.ResourceManager.DependencyInjection;

public static class ResourceManagerServiceCollectionExtensions
{
    public static IServiceCollection AddResourceManager(this IServiceCollection services)
    {
        services.TryAddSingleton<ResourceCatalogService>();
        services.TryAddSingleton<ResourceDictionaryService>();
        services.TryAddTransient<AssetDropHandler>();
        return services;
    }
}
