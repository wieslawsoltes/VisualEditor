using VisualEditor.DesignSurface.Controls;
using VisualEditor.ResourceManager.DragDrop;

namespace VisualEditor.ResourceManager.Extensions;

public static class DesignSurfaceExtensions
{
    public static void EnableAssetDrop(this DesignSurfaceControl surface, AssetDropHandler handler)
    {
        if (surface is null)
        {
            throw new ArgumentNullException(nameof(surface));
        }

        if (handler is null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        surface.RegisterDropHandler(handler);
    }
}
