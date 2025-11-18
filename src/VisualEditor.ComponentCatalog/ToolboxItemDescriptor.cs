namespace VisualEditor.ComponentCatalog;

public sealed class ToolboxItemDescriptor
{
    public ToolboxItemDescriptor(
        string id,
        string displayName,
        string category,
        string iconGlyph,
        string defaultXaml,
        IReadOnlyList<string>? supportedContainers = null,
        IReadOnlyDictionary<string, string>? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Id cannot be empty", nameof(id));
        }

        Id = id;
        DisplayName = displayName;
        Category = category;
        IconGlyph = iconGlyph;
        DefaultXaml = defaultXaml;
        SupportedContainers = supportedContainers ?? Array.Empty<string>();
        Metadata = metadata ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    public string Id { get; }
    public string DisplayName { get; }
    public string Category { get; }
    public string IconGlyph { get; }
    public string DefaultXaml { get; }
    public IReadOnlyList<string> SupportedContainers { get; }
    public IReadOnlyDictionary<string, string> Metadata { get; }
}
