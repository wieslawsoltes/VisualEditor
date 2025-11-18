using VisualEditor.Core.Telemetry;

namespace VisualEditor.Core.DependencyInjection;

public sealed class VisualEditorCoreOptions
{
    /// <summary>
    /// Used for telemetry sources (ActivitySource/Meter naming).
    /// </summary>
    public string ApplicationName { get; set; } = "VisualEditor";

    /// <summary>
    /// Optional path to a JSON remote-configuration file powering feature flags.
    /// </summary>
    public string? RemoteConfigurationPath { get; set; }

    /// <summary>
    /// Allows callers to override the default telemetry client implementation.
    /// </summary>
    public Func<IServiceProvider, ITelemetryClient>? TelemetryClientFactory { get; set; }
}
