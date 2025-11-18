using Avalonia;
using Avalonia.Media;

namespace VisualEditor.DesignSurface.Overlays;

public sealed class OverlayRenderContext
{
    public OverlayRenderContext(Matrix contentTransform, Rect viewport, double zoom)
    {
        ContentTransform = contentTransform;
        Viewport = viewport;
        Zoom = zoom;
    }

    public Matrix ContentTransform { get; }

    public Rect Viewport { get; }

    public double Zoom { get; }
}
