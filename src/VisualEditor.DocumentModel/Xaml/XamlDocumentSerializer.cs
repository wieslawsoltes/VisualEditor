using System.Xml.Linq;

namespace VisualEditor.DocumentModel.Xaml;

/// <summary>
/// Basic serializer that converts between XDocument and the design-time XAML model.
/// This is a placeholder until the dedicated XamlX-powered pipeline is wired in Phase 4.
/// </summary>
public sealed class XamlDocumentSerializer : IXamlDocumentSerializer
{
    public XamlDocument Deserialize(string xaml, string filePath)
    {
        if (string.IsNullOrWhiteSpace(xaml))
        {
            throw new ArgumentException("XAML content cannot be empty", nameof(xaml));
        }

        var doc = XDocument.Parse(xaml, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
        if (doc.Root is null)
        {
            throw new InvalidOperationException("XAML document does not contain a root element.");
        }

        var root = Convert(doc.Root);
        return new XamlDocument(filePath, root);
    }

    public string Serialize(XamlDocument document)
    {
        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        var element = Convert(document.Root);
        var xdoc = new XDocument(element);
        return xdoc.ToString(SaveOptions.DisableFormatting);
    }

    private static XamlNode Convert(XElement element)
    {
        var attributes = element.Attributes()
            .ToDictionary(a => a.Name.ToString(), a => (string?)a.Value);
        var children = element.Elements().Select(Convert).ToList();
        var content = element.HasElements ? null : element.Value;
        return new XamlNode(element.Name.LocalName, element.Name.NamespaceName, attributes, children, content);
    }

    private static XElement Convert(XamlNode node)
    {
        var name = string.IsNullOrWhiteSpace(node.Namespace) ? node.Name : XName.Get(node.Name, node.Namespace);
        var element = new XElement(name);
        foreach (var attribute in node.Attributes)
        {
            element.SetAttributeValue(attribute.Key, attribute.Value);
        }

        if (node.Children.Count > 0)
        {
            foreach (var child in node.Children)
            {
                element.Add(Convert(child));
            }
        }
        else if (!string.IsNullOrWhiteSpace(node.Content))
        {
            element.Value = node.Content;
        }

        return element;
    }
}
