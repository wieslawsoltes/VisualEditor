using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.Collaboration.ChangeTracking;
using VisualEditor.Collaboration.Comments;
using VisualEditor.Collaboration.Presence;
using VisualEditor.XamlEditing.Collaboration;
using VisualEditor.XamlEditing.Diagnostics;
using VisualEditor.XamlEditing.Language;
using VisualEditor.XamlEditing.Sync;
using VisualEditor.XamlEditing.Validation;

namespace VisualEditor.XamlEditing.DependencyInjection;

public static class XamlEditingServiceCollectionExtensions
{
    public static IServiceCollection AddXamlEditingServices(this IServiceCollection services)
    {
        services.TryAddSingleton<IXamlLanguageService, XamlLanguageService>();
        services.TryAddSingleton<XamlDiffService>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IXamlDiagnosticsService, BasicXamlDiagnosticsService>());
        services.TryAddSingleton<XamlValidationPipeline>();
        services.TryAddSingleton<BidirectionalSyncService>();
        services.TryAddSingleton<IPresenceService, PresenceService>();
        services.TryAddSingleton<CommentService>();
        services.TryAddSingleton<ChangeTrackingService>();
        services.TryAddTransient<CommentSynchronizationService>();
        return services;
    }
}
