using System.Collections.Generic;

namespace VisualEditor.ComponentCatalog;

public sealed class ToolboxCatalogBuilder
{
    private readonly List<ToolboxSection> _sections = new();
    private readonly Dictionary<string, ToolboxItemDescriptor> _items = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, ToolboxItemDescriptor> Items => _items;
    public IReadOnlyList<ToolboxSection> Sections => _sections;

    public ToolboxCatalogBuilder AddSection(string name, Action<ToolboxSectionBuilder> configure)
    {
        var builder = new ToolboxSectionBuilder(this);
        configure(builder);
        var section = builder.Build(name);
        _sections.Add(section);
        return this;
    }

    public ToolboxCatalog Build()
        => ToolboxCatalog.FromBuilder(this);

    internal void Register(ToolboxItemDescriptor descriptor)
    {
        _items[descriptor.Id] = descriptor;
    }

    public sealed class ToolboxSectionBuilder
    {
        private readonly ToolboxCatalogBuilder _catalogBuilder;
        private readonly List<ToolboxItemDescriptor> _items = new();

        public ToolboxSectionBuilder(ToolboxCatalogBuilder catalogBuilder)
        {
            _catalogBuilder = catalogBuilder;
        }

        public ToolboxSectionBuilder AddItem(ToolboxItemDescriptor descriptor)
        {
            _items.Add(descriptor);
            _catalogBuilder.Register(descriptor);
            return this;
        }

        public ToolboxSection Build(string name)
        {
            return new ToolboxSection(name, _items.ToArray());
        }
    }
}
