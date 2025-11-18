using System.Linq;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Language;

public sealed record SyntaxNodeInfo(string Name, string? Namespace, IReadOnlyDictionary<string, string?> Attributes, IReadOnlyList<SyntaxNodeInfo> Children)
{
    public static SyntaxNodeInfo FromXamlNode(XamlNode node)
    {
        return new SyntaxNodeInfo(
            node.Name,
            node.Namespace,
            new Dictionary<string, string?>(node.Attributes),
            node.Children.Select(FromXamlNode).ToArray());
    }
}
