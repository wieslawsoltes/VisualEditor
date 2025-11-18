using Avalonia;

namespace VisualEditor.DesignSurface.Tree;

public interface IDesignTreeMirror
{
    event EventHandler? TreeChanged;

    IReadOnlyList<DesignTreeNode> Nodes { get; }

    void Update(IEnumerable<DesignTreeNode> nodes);

    DesignTreeNode? HitTest(Point point);
}
