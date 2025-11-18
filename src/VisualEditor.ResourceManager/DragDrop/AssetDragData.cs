using System.Text.Json;
using Avalonia.Input;
using VisualEditor.ResourceManager.Models;

namespace VisualEditor.ResourceManager.DragDrop;

public static class AssetDragData
{
    public const string DataFormat = "VisualEditor.Asset";

    public static bool TryGetDescriptor(IDataObject dataObject, out AssetDescriptor? descriptor)
    {
        descriptor = null;
        if (!dataObject.Contains(DataFormat))
        {
            return false;
        }

        var json = dataObject.Get(DataFormat) as string;
        if (json is null)
        {
            return false;
        }

        descriptor = JsonSerializer.Deserialize<AssetDescriptor>(json);
        return descriptor is not null;
    }
}
