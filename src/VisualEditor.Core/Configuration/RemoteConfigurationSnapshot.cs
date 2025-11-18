namespace VisualEditor.Core.Configuration;

public sealed class RemoteConfigurationSnapshot
{
    public static readonly RemoteConfigurationSnapshot Empty = new(
        DateTimeOffset.MinValue,
        new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

    public RemoteConfigurationSnapshot(
        DateTimeOffset fetchedAt,
        IReadOnlyDictionary<string, bool> flags,
        IReadOnlyDictionary<string, string> settings)
    {
        FetchedAt = fetchedAt;
        Flags = flags;
        Settings = settings;
    }

    public DateTimeOffset FetchedAt { get; }

    public IReadOnlyDictionary<string, bool> Flags { get; }

    public IReadOnlyDictionary<string, string> Settings { get; }
}
