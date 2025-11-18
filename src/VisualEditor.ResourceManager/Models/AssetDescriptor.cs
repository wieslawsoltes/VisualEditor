namespace VisualEditor.ResourceManager.Models;

public sealed class AssetDescriptor
{
    public AssetDescriptor(string id, string name, string relativePath, AssetKind kind, IReadOnlyList<string>? tags = null, IReadOnlyDictionary<string, string>? metadata = null)
    {
        Id = id;
        Name = name;
        RelativePath = relativePath;
        Kind = kind;
        Tags = tags ?? Array.Empty<string>();
        Metadata = metadata ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    public string Id { get; }

    public string Name { get; }

    public string RelativePath { get; }

    public AssetKind Kind { get; }

    public IReadOnlyList<string> Tags { get; }

    public IReadOnlyDictionary<string, string> Metadata { get; }
}
