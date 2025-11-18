using System.Text.Json;
using Avalonia.Input;
using VisualEditor.ComponentCatalog;

namespace VisualEditor.DesignSurface.DragDrop;

public static class ToolboxDragData
{
    public const string DataFormat = "VisualEditor.ToolboxItem";

    public static bool TryGetDescriptor(IDataObject dataObject, IToolboxCatalog catalog, out ToolboxItemDescriptor? descriptor)
    {
        descriptor = null;
        if (!dataObject.Contains(DataFormat))
        {
            return false;
        }

        var payloadJson = dataObject.Get(DataFormat) as string;
        if (payloadJson is null)
        {
            return false;
        }

        var payload = JsonSerializer.Deserialize<ToolboxDragPayload>(payloadJson);
        if (payload is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(payload.Id) && catalog.TryGetItem(payload.Id, out descriptor))
        {
            return true;
        }

        descriptor = new ToolboxItemDescriptor(
            payload.Id ?? Guid.NewGuid().ToString(),
            payload.DisplayName ?? payload.Id ?? "Toolbox Item",
            payload.Category ?? "General",
            payload.IconGlyph ?? string.Empty,
            payload.DefaultXaml ?? string.Empty);
        return true;
    }

    private sealed class ToolboxDragPayload
    {
        public string? Id { get; set; }
        public string? DisplayName { get; set; }
        public string? Category { get; set; }
        public string? IconGlyph { get; set; }
        public string? DefaultXaml { get; set; }
    }
}
