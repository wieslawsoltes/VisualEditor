using System.Xml.Linq;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Language;

public sealed class XamlLanguageService : IXamlLanguageService
{
    private readonly IXamlDocumentSerializer _serializer;

    public XamlLanguageService(IXamlDocumentSerializer serializer)
    {
        _serializer = serializer;
    }

    public SyntaxNodeInfo Parse(string xaml)
    {
        var document = _serializer.Deserialize(xaml, "memory.axaml");
        return SyntaxNodeInfo.FromXamlNode(document.Root);
    }

    public string Format(string xaml)
    {
        var doc = XDocument.Parse(xaml, LoadOptions.PreserveWhitespace);
        return doc.ToString(SaveOptions.None);
    }

    public SemanticInfo GetSemanticInfo(XamlDocument document)
    {
        var namespaces = CollectNamespaces(document.Root);
        var root = SyntaxNodeInfo.FromXamlNode(document.Root);
        return new SemanticInfo(new[] { root }, namespaces);
    }

    private static IReadOnlyDictionary<string, string> CollectNamespaces(XamlNode node)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var attribute in node.Attributes)
        {
            if (attribute.Key.StartsWith("xmlns:", StringComparison.OrdinalIgnoreCase))
            {
                var prefix = attribute.Key.Split(':')[1];
                if (!dict.ContainsKey(prefix))
                {
                    dict[prefix] = attribute.Value ?? string.Empty;
                }
            }
        }

        foreach (var child in node.Children)
        {
            var childNamespaces = CollectNamespaces(child);
            foreach (var pair in childNamespaces)
            {
                dict.TryAdd(pair.Key, pair.Value);
            }
        }

        return dict;
    }
}
