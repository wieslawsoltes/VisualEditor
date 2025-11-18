namespace VisualEditor.Core.Configuration;

public interface IFeatureFlagService
{
    bool IsEnabled(string flagName);

    void SetOverride(string flagName, bool? isEnabled);

    ValueTask RefreshAsync(CancellationToken cancellationToken = default);

    RemoteConfigurationSnapshot Current { get; }
}
