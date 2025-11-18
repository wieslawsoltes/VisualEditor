using VisualEditor.ResourceManager.Models;

namespace VisualEditor.ResourceManager.Services;

public sealed class ResourceCatalogService
{
    private readonly List<AssetDescriptor> _assets = new();

    public IReadOnlyCollection<AssetDescriptor> Assets => _assets;

    public void Seed(IEnumerable<AssetDescriptor> descriptors)
    {
        _assets.Clear();
        _assets.AddRange(descriptors);
    }

    public void AddAsset(AssetDescriptor descriptor)
    {
        _assets.RemoveAll(a => a.Id == descriptor.Id);
        _assets.Add(descriptor);
    }

    public IReadOnlyList<AssetDescriptor> Search(AssetSearchQuery query)
    {
        IEnumerable<AssetDescriptor> results = _assets;
        if (!string.IsNullOrWhiteSpace(query.Text))
        {
            results = results.Where(a => a.Name.Contains(query.Text, StringComparison.OrdinalIgnoreCase));
        }

        if (query.Kind.HasValue)
        {
            results = results.Where(a => a.Kind == query.Kind.Value);
        }

        if (query.Tags.Count > 0)
        {
            results = results.Where(a => query.Tags.All(tag => a.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)));
        }

        return results.ToList();
    }
}
