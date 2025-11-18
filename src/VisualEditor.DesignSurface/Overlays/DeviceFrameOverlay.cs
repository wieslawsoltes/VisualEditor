using Avalonia;
using Avalonia.Media;

namespace VisualEditor.DesignSurface.Overlays;

public sealed class DeviceFrameOverlay : IDesignOverlay
{
    private Size _frameSize;
    private double _scale;

    public DeviceFrameOverlay(Size frameSize, double scale)
    {
        _frameSize = frameSize;
        _scale = scale;
    }

    public void Update(Size frameSize, double scale)
    {
        _frameSize = frameSize;
        _scale = scale;
    }

    public void Render(DrawingContext context, OverlayRenderContext renderContext)
    {
        var viewport = renderContext.Viewport;
        var width = _frameSize.Width * _scale;
        var height = _frameSize.Height * _scale;
        var rect = new Rect(
            viewport.Center.X - width / 2,
            viewport.Center.Y - height / 2,
            width,
            height);

        var brush = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255));
        var pen = new Pen(new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)), 2);
        context.DrawRectangle(brush, pen, rect);
    }
}
