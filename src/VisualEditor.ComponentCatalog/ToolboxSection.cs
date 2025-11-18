namespace VisualEditor.ComponentCatalog;

public sealed class ToolboxSection
{
    public ToolboxSection(string name, IReadOnlyList<ToolboxItemDescriptor> items)
    {
        Name = name;
        Items = items;
    }

    public string Name { get; }

    public IReadOnlyList<ToolboxItemDescriptor> Items { get; }
}
