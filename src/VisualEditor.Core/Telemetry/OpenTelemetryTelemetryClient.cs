using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace VisualEditor.Core.Telemetry;

public sealed class OpenTelemetryTelemetryClient : ITelemetryClient, IDisposable
{
    private readonly ActivitySource _activitySource;
    private readonly Meter _meter;
    private readonly ConcurrentDictionary<string, Counter<double>> _counters = new();

    public OpenTelemetryTelemetryClient(string sourceName)
    {
        if (string.IsNullOrWhiteSpace(sourceName))
        {
            throw new ArgumentException("Source name cannot be empty", nameof(sourceName));
        }

        _activitySource = new ActivitySource(sourceName);
        _meter = new Meter(sourceName);
    }

    public void TrackEvent(string name, IReadOnlyDictionary<string, object?>? properties = null)
    {
        using var activity = _activitySource.StartActivity(name, ActivityKind.Internal);
        if (activity is null || properties is null)
        {
            return;
        }

        foreach (var property in properties)
        {
            activity.SetTag(property.Key, property.Value);
        }
    }

    public void TrackMetric(string name, double value, IReadOnlyDictionary<string, object?>? properties = null)
    {
        var counter = _counters.GetOrAdd(name, n => _meter.CreateCounter<double>(n));
        TagList tags = default;
        if (properties is not null)
        {
            foreach (var property in properties)
            {
                tags.Add(property.Key, property.Value);
            }
        }

        counter.Add(value, tags);
    }

    public void TrackException(Exception exception, IReadOnlyDictionary<string, object?>? properties = null)
    {
        if (exception is null)
        {
            throw new ArgumentNullException(nameof(exception));
        }

        using var activity = _activitySource.StartActivity("exception", ActivityKind.Internal);
        activity?.SetTag("exception.type", exception.GetType().FullName);
        activity?.SetTag("exception.message", exception.Message);
        if (properties is not null)
        {
            foreach (var property in properties)
            {
                activity?.SetTag(property.Key, property.Value);
            }
        }
    }

    public void Dispose()
    {
        _meter.Dispose();
        _activitySource.Dispose();
        GC.SuppressFinalize(this);
    }
}
