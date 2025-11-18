using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.AnimationTimeline.Services;

namespace VisualEditor.AnimationTimeline.DependencyInjection;

public static class AnimationTimelineServiceCollectionExtensions
{
    public static IServiceCollection AddAnimationTimeline(this IServiceCollection services)
    {
        services.TryAddTransient<TimelinePlaybackService>();
        return services;
    }
}
