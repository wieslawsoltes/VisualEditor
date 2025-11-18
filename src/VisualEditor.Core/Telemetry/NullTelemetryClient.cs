namespace VisualEditor.Core.Telemetry;

public sealed class NullTelemetryClient : ITelemetryClient
{
    public static readonly ITelemetryClient Instance = new NullTelemetryClient();

    private NullTelemetryClient()
    {
    }

    public void TrackEvent(string name, IReadOnlyDictionary<string, object?>? properties = null)
    {
    }

    public void TrackMetric(string name, double value, IReadOnlyDictionary<string, object?>? properties = null)
    {
    }

    public void TrackException(Exception exception, IReadOnlyDictionary<string, object?>? properties = null)
    {
    }
}
