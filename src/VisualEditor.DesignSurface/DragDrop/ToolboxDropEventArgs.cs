using Avalonia;
using VisualEditor.ComponentCatalog;

namespace VisualEditor.DesignSurface.DragDrop;

public sealed class ToolboxDropEventArgs : EventArgs
{
    public ToolboxDropEventArgs(ToolboxItemDescriptor descriptor, Point dropPosition, int insertionIndex, string? targetNodeId)
    {
        Descriptor = descriptor;
        DropPosition = dropPosition;
        InsertionIndex = insertionIndex;
        TargetNodeId = targetNodeId;
    }

    public ToolboxItemDescriptor Descriptor { get; }

    public Point DropPosition { get; }

    public int InsertionIndex { get; }

    public string? TargetNodeId { get; }
}
