using Avalonia;

namespace VisualEditor.DesignSurface.Tree;

public sealed class DesignTreeMirror : IDesignTreeMirror
{
    private readonly List<DesignTreeNode> _nodes = new();

    public event EventHandler? TreeChanged;

    public IReadOnlyList<DesignTreeNode> Nodes => _nodes;

    public void Update(IEnumerable<DesignTreeNode> nodes)
    {
        if (nodes is null)
        {
            throw new ArgumentNullException(nameof(nodes));
        }

        _nodes.Clear();
        _nodes.AddRange(nodes);
        TreeChanged?.Invoke(this, EventArgs.Empty);
    }

    public DesignTreeNode? HitTest(Point point)
    {
        for (var i = _nodes.Count - 1; i >= 0; i--)
        {
            var node = _nodes[i];
            if (node.Bounds.Contains(point))
            {
                return node;
            }
        }

        return null;
    }
}
