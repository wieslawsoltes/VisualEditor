using Avalonia;

namespace VisualEditor.DesignSurface.Tree;

public sealed record DesignTreeNode(
    string Id,
    string? ParentId,
    Rect Bounds,
    string TypeName);
