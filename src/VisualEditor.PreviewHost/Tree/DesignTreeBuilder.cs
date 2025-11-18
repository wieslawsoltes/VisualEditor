using Avalonia;
using VisualEditor.DesignSurface.Tree;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.PreviewHost.Tree;

/// <summary>
/// Generates a lightweight design tree mirror by walking the parsed XAML document.
/// This stand-in will be replaced with live metrics provided by the preview runtime once available.
/// </summary>
public sealed class DesignTreeBuilder
{
    private const double NodeHeight = 56;
    private const double NodeSpacing = 8;
    private const double Indent = 24;

    public IReadOnlyList<DesignTreeNode> Build(XamlDocument document)
    {
        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        var nodes = new List<DesignTreeNode>();
        double currentY = 0;
        Traverse(document.Root, parentId: null, depth: 0, ref currentY, nodes);
        return nodes;
    }

    private void Traverse(XamlNode node, string? parentId, int depth, ref double currentY, ICollection<DesignTreeNode> nodes)
    {
        var id = ResolveId(node);
        var bounds = new Rect(Indent * depth, currentY, Math.Max(120, 320 - depth * 10), NodeHeight);
        nodes.Add(new DesignTreeNode(id, parentId, bounds, node.Name));
        currentY += NodeHeight + NodeSpacing;

        foreach (var child in node.Children)
        {
            Traverse(child, id, depth + 1, ref currentY, nodes);
        }
    }

    private static string ResolveId(XamlNode node)
    {
        if (node.Attributes.TryGetValue("x:Name", out var name) && !string.IsNullOrWhiteSpace(name))
        {
            return name!;
        }

        if (node.Attributes.TryGetValue("Name", out var fallback) && !string.IsNullOrWhiteSpace(fallback))
        {
            return fallback!;
        }

        return $"{node.Name}_{Guid.NewGuid():N}";
    }
}
