using System.Text.Json;

namespace VisualEditor.Core.Configuration;

public sealed class JsonRemoteConfigurationProvider : IRemoteConfigurationProvider
{
    private readonly string _filePath;

    public JsonRemoteConfigurationProvider(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public async Task<RemoteConfigurationSnapshot> FetchAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            return RemoteConfigurationSnapshot.Empty;
        }

        await using var stream = File.OpenRead(_filePath);
        var payload = await JsonSerializer.DeserializeAsync<RemoteConfigurationPayload>(stream, cancellationToken: cancellationToken)
                      ?? new RemoteConfigurationPayload();

        var flags = payload.Flags is null
            ? new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, bool>(payload.Flags, StringComparer.OrdinalIgnoreCase);
        var settings = payload.Settings is null
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(payload.Settings, StringComparer.OrdinalIgnoreCase);

        return new RemoteConfigurationSnapshot(DateTimeOffset.UtcNow, flags, settings);
    }

    private sealed class RemoteConfigurationPayload
    {
        public Dictionary<string, bool>? Flags { get; set; }
        public Dictionary<string, string>? Settings { get; set; }
    }
}
