using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.Core.Configuration;
using VisualEditor.Core.Messaging;
using VisualEditor.Core.Persistence;
using VisualEditor.Core.Rendering;
using VisualEditor.Core.Telemetry;
using VisualEditor.Core.UndoRedo;

namespace VisualEditor.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddVisualEditorCore(
        this IServiceCollection services,
        Action<VisualEditorCoreOptions>? configure = null)
    {
        var options = new VisualEditorCoreOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);

        services.TryAddSingleton<IEventBus, EventBus>();
        services.TryAddSingleton<IUndoRedoService, UndoRedoService>();
        services.TryAddSingleton<ITelemetryClient>(sp =>
            options.TelemetryClientFactory?.Invoke(sp)
            ?? new OpenTelemetryTelemetryClient(options.ApplicationName));

        if (!string.IsNullOrWhiteSpace(options.RemoteConfigurationPath))
        {
            services.TryAddSingleton<IRemoteConfigurationProvider>(
                new JsonRemoteConfigurationProvider(options.RemoteConfigurationPath!));
        }
        else
        {
            services.TryAddSingleton<IRemoteConfigurationProvider, InMemoryRemoteConfigurationProvider>();
        }

        services.TryAddSingleton<IFeatureFlagService, FeatureFlagService>();
        services.TryAddSingleton<IRenderSandboxHost, NullRenderSandboxHost>();
        services.TryAddSingleton<IProjectPersistenceService, FileSystemProjectPersistenceService>();

        return services;
    }

    public static IServiceCollection AddModule<TModule>(this IServiceCollection services)
        where TModule : IServiceModule, new()
    {
        var module = new TModule();
        module.ConfigureServices(services);
        return services;
    }
}
