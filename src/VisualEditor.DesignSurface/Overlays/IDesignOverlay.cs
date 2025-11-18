using Avalonia.Media;

namespace VisualEditor.DesignSurface.Overlays;

public interface IDesignOverlay
{
    void Render(DrawingContext context, OverlayRenderContext renderContext);
}
