namespace VisualEditor.ComponentCatalog;

public interface IToolboxCatalog
{
    IEnumerable<ToolboxSection> GetSections();

    bool TryGetItem(string id, out ToolboxItemDescriptor? descriptor);
}
