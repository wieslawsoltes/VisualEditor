namespace VisualEditor.Core.Configuration;

public interface IRemoteConfigurationProvider
{
    Task<RemoteConfigurationSnapshot> FetchAsync(CancellationToken cancellationToken = default);
}
