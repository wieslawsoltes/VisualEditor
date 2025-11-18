using Avalonia;
using Avalonia.Media;

namespace VisualEditor.DesignSurface.Overlays;

public sealed class PlaceholderOverlay : IDesignOverlay
{
    public PlaceholderOverlay(Rect bounds)
    {
        Bounds = bounds;
    }

    public Rect Bounds { get; }

    public void Render(DrawingContext context, OverlayRenderContext renderContext)
    {
        var brush = new SolidColorBrush(Color.FromArgb(50, 33, 150, 243));
        var pen = new Pen(Brushes.DodgerBlue, 1 / renderContext.Zoom, dashStyle: DashStyle.Dot);
        context.FillRectangle(brush, Bounds);
        context.DrawRectangle(null, pen, Bounds);
    }
}
