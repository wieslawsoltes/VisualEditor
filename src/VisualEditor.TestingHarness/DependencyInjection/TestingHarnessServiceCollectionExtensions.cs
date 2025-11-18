using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VisualEditor.TestingHarness.Behavior;
using VisualEditor.TestingHarness.Snapshot;

namespace VisualEditor.TestingHarness.DependencyInjection;

public static class TestingHarnessServiceCollectionExtensions
{
    public static IServiceCollection AddTestingHarness(this IServiceCollection services)
    {
        services.TryAddSingleton<SnapshotService>();
        services.TryAddSingleton<BehaviorTestService>();
        return services;
    }
}
