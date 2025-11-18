using Avalonia;

namespace VisualEditor.DesignSurface.Controls;

/// <summary>
/// Represents the current zoom and pan state for the design surface.
/// </summary>
public sealed class ViewportState
{
    public double Zoom { get; init; } = 1.0;

    public Vector Offset { get; init; } = Vector.Zero;

    public bool SnapToGrid { get; init; } = true;

    public double GridSize { get; init; } = 8.0;
}
