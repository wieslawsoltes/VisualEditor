using Avalonia;

namespace VisualEditor.DesignSurface.Grids;

public sealed class SnapGridService : ISnapGridService
{
    public double GridSize { get; set; } = 8.0;

    public bool IsEnabled { get; set; } = true;

    public Point Snap(Point point)
    {
        if (!IsEnabled || GridSize <= 0)
        {
            return point;
        }

        double Snap(double value) => Math.Round(value / GridSize) * GridSize;

        return new Point(Snap(point.X), Snap(point.Y));
    }
}
