using Avalonia;
using Avalonia.Input;
using VisualEditor.DesignSurface.Controls;

namespace VisualEditor.DesignSurface.DragDrop;

public interface IDesignSurfaceDropHandler
{
    bool CanHandle(DragEventArgs args);

    DropPreview CreatePreview(DesignSurfaceControl surface, DragEventArgs args);

    Task HandleDropAsync(DesignSurfaceControl surface, DragEventArgs args, CancellationToken cancellationToken = default);
}

public sealed record DropPreview(Rect Bounds, object? Payload = null);
