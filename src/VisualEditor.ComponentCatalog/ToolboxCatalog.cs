using System.Linq;

namespace VisualEditor.ComponentCatalog;

public sealed class ToolboxCatalog : IToolboxCatalog
{
    private readonly Dictionary<string, ToolboxItemDescriptor> _items;
    private readonly IReadOnlyList<ToolboxSection> _sections;

    private ToolboxCatalog(Dictionary<string, ToolboxItemDescriptor> items, IReadOnlyList<ToolboxSection> sections)
    {
        _items = items;
        _sections = sections;
    }

    public static ToolboxCatalog Create(Action<ToolboxCatalogBuilder> configure)
    {
        var builder = new ToolboxCatalogBuilder();
        configure(builder);
        return builder.Build();
    }

    public IEnumerable<ToolboxSection> GetSections() => _sections;

    public bool TryGetItem(string id, out ToolboxItemDescriptor? descriptor)
        => _items.TryGetValue(id, out descriptor);

    internal static ToolboxCatalog FromBuilder(ToolboxCatalogBuilder builder)
    {
        var items = builder.Items.ToDictionary(kvp => kvp.Key, kvp => kvp.Value, StringComparer.OrdinalIgnoreCase);
        var sections = builder.Sections.ToList();
        return new ToolboxCatalog(items, sections);
    }
}
