using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.Collaboration.ChangeTracking;
using VisualEditor.Collaboration.Comments;
using VisualEditor.Collaboration.Presence;

namespace VisualEditor.Collaboration.DependencyInjection;

public static class CollaborationServiceCollectionExtensions
{
    public static IServiceCollection AddCollaborationServices(this IServiceCollection services)
    {
        services.TryAddSingleton<IPresenceService, PresenceService>();
        services.TryAddSingleton<CommentService>();
        services.TryAddSingleton<ChangeTrackingService>();
        return services;
    }
}
