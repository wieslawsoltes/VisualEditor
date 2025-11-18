namespace VisualEditor.ResourceManager.Models;

public sealed class AssetSearchQuery
{
    public string Text { get; init; } = string.Empty;

    public AssetKind? Kind { get; init; }

    public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();
}
