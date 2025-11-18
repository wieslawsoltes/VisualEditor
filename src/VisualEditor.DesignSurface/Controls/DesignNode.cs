using Avalonia;

namespace VisualEditor.DesignSurface.Controls;

public sealed class DesignNode
{
    public string Id { get; init; } = Guid.NewGuid().ToString();

    public string? ParentId { get; init; }

    public Rect Bounds { get; set; }

    public bool IsSelected { get; set; }

    public string TypeName { get; init; } = string.Empty;
}
