using System.Collections.Concurrent;

namespace VisualEditor.Core.Configuration;

public sealed class FeatureFlagService : IFeatureFlagService
{
    private readonly IRemoteConfigurationProvider _provider;
    private readonly ConcurrentDictionary<string, bool?> _overrides = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private RemoteConfigurationSnapshot _snapshot = RemoteConfigurationSnapshot.Empty;

    public FeatureFlagService(IRemoteConfigurationProvider provider)
    {
        _provider = provider;
    }

    public RemoteConfigurationSnapshot Current => _snapshot;

    public bool IsEnabled(string flagName)
    {
        if (string.IsNullOrWhiteSpace(flagName))
        {
            throw new ArgumentException("Flag name cannot be null or empty", nameof(flagName));
        }

        if (_overrides.TryGetValue(flagName, out var manual) && manual.HasValue)
        {
            return manual.Value;
        }

        if (_snapshot.Flags.TryGetValue(flagName, out var configured))
        {
            return configured;
        }

        return false;
    }

    public void SetOverride(string flagName, bool? isEnabled)
    {
        if (string.IsNullOrWhiteSpace(flagName))
        {
            throw new ArgumentException("Flag name cannot be null or empty", nameof(flagName));
        }

        if (isEnabled.HasValue)
        {
            _overrides[flagName] = isEnabled.Value;
        }
        else
        {
            _overrides.TryRemove(flagName, out _);
        }
    }

    public async ValueTask RefreshAsync(CancellationToken cancellationToken = default)
    {
        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _snapshot = await _provider.FetchAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _refreshLock.Release();
        }
    }
}
