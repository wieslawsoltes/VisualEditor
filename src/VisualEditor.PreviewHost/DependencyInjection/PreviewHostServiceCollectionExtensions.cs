using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.Core.Rendering;
using VisualEditor.DesignSurface.Tree;
using VisualEditor.PreviewHost.HotReload;
using VisualEditor.PreviewHost.Sandbox;

namespace VisualEditor.PreviewHost.DependencyInjection;

public static class PreviewHostServiceCollectionExtensions
{
    public static IServiceCollection AddPreviewHost(this IServiceCollection services, Action<PreviewRuntimeOptions>? configure = null)
    {
        services.TryAddSingleton<IDesignTreeMirror, DesignTreeMirror>();
        services.TryAddSingleton<PreviewRuntimeOptions>(sp =>
        {
            var options = new PreviewRuntimeOptions();
            configure?.Invoke(options);
            return options;
        });
        services.TryAddSingleton<PreviewProcessManager>();
        services.TryAddSingleton<IRenderSandboxHost, PreviewSandboxHost>();
        services.TryAddSingleton<HotReloadBridge>();
        services.TryAddSingleton<HotReloadSessionFactory>();
        return services;
    }
}
