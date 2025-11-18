namespace VisualEditor.Core.Telemetry;

public interface ITelemetryClient
{
    void TrackEvent(string name, IReadOnlyDictionary<string, object?>? properties = null);

    void TrackMetric(string name, double value, IReadOnlyDictionary<string, object?>? properties = null);

    void TrackException(Exception exception, IReadOnlyDictionary<string, object?>? properties = null);
}
