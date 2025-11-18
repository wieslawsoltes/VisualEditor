namespace VisualEditor.Core.Configuration;

public sealed class InMemoryRemoteConfigurationProvider : IRemoteConfigurationProvider
{
    private RemoteConfigurationSnapshot _snapshot = RemoteConfigurationSnapshot.Empty;

    public void Seed(RemoteConfigurationSnapshot snapshot)
    {
        _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
    }

    public Task<RemoteConfigurationSnapshot> FetchAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_snapshot);
}
