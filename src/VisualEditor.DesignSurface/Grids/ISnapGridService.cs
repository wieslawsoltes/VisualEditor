using Avalonia;

namespace VisualEditor.DesignSurface.Grids;

public interface ISnapGridService
{
    double GridSize { get; set; }
    bool IsEnabled { get; set; }

    Point Snap(Point point);
}
