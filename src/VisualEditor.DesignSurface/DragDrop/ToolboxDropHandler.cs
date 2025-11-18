using Avalonia;
using Avalonia.Input;
using VisualEditor.ComponentCatalog;
using VisualEditor.DesignSurface.Controls;

namespace VisualEditor.DesignSurface.DragDrop;

public sealed class ToolboxDropHandler : IDesignSurfaceDropHandler
{
    private readonly IToolboxCatalog _catalog;

    public ToolboxDropHandler(IToolboxCatalog catalog)
    {
        _catalog = catalog;
    }

    public bool CanHandle(DragEventArgs args)
        => args.Data.Contains(ToolboxDragData.DataFormat);

    public DropPreview CreatePreview(DesignSurfaceControl surface, DragEventArgs args)
    {
        if (!TryGetDescriptor(args, out var descriptor))
        {
            return new DropPreview(default);
        }

        var position = args.GetPosition(surface);
        var contentPoint = surface.ToContentPoint(position);
        var size = EstimateSize(descriptor);
        var rect = new Rect(contentPoint, size);
        return new DropPreview(rect, descriptor);
    }

    public Task HandleDropAsync(DesignSurfaceControl surface, DragEventArgs args, CancellationToken cancellationToken = default)
    {
        if (!TryGetDescriptor(args, out var descriptor))
        {
            return Task.CompletedTask;
        }

        var position = surface.ToContentPoint(args.GetPosition(surface));
        var (targetNode, insertionIndex) = surface.CalculateInsertion(position);
        surface.RaiseToolboxDrop(new ToolboxDropEventArgs(descriptor, position, insertionIndex, targetNode?.Id));
        return Task.CompletedTask;
    }

    private bool TryGetDescriptor(DragEventArgs args, out ToolboxItemDescriptor descriptor)
    {
        if (ToolboxDragData.TryGetDescriptor(args.Data, _catalog, out var resolved) && resolved is not null)
        {
            descriptor = resolved;
            return true;
        }

        descriptor = null!;
        return false;
    }

    private static Size EstimateSize(ToolboxItemDescriptor descriptor)
    {
        if (descriptor.Metadata.TryGetValue("width", out var widthText) &&
            descriptor.Metadata.TryGetValue("height", out var heightText) &&
            double.TryParse(widthText, out var width) &&
            double.TryParse(heightText, out var height))
        {
            return new Size(Math.Max(20, width), Math.Max(20, height));
        }

        return new Size(120, 48);
    }
}
