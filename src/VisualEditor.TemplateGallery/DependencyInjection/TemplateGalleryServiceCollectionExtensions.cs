using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.TemplateGallery.Services;

namespace VisualEditor.TemplateGallery.DependencyInjection;

public static class TemplateGalleryServiceCollectionExtensions
{
    public static IServiceCollection AddTemplateGallery(this IServiceCollection services)
    {
        services.TryAddSingleton<TemplateCatalogService>();
        services.TryAddSingleton<TemplatePackageService>();
        return services;
    }
}
