using Avalonia;
using Avalonia.Media;

namespace VisualEditor.DesignSurface.Overlays;

public sealed class SelectionOverlay : IDesignOverlay
{
    public SelectionOverlay(Rect bounds)
    {
        Bounds = bounds;
    }

    public Rect Bounds { get; }

    public void Render(DrawingContext context, OverlayRenderContext renderContext)
    {
        var pen = new Pen(Brushes.DeepSkyBlue, 1 / renderContext.Zoom, dashStyle: DashStyle.Dash);
        context.DrawRectangle(null, pen, Bounds);
    }
}
