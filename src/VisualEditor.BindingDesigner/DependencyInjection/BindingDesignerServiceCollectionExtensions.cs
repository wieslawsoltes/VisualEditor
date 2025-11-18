using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.BindingDesigner.Services;

namespace VisualEditor.BindingDesigner.DependencyInjection;

public static class BindingDesignerServiceCollectionExtensions
{
    public static IServiceCollection AddBindingDesigner(this IServiceCollection services)
    {
        services.TryAddSingleton<BindingExpressionValidator>();
        services.TryAddSingleton<BindingSuggestionService>();
        return services;
    }
}
