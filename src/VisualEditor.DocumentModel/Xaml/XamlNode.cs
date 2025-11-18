namespace VisualEditor.DocumentModel.Xaml;

/// <summary>
/// Lightweight representation of a XAML element used for design-time operations.
/// </summary>
public sealed class XamlNode
{
    public XamlNode(
        string name,
        string? @namespace = null,
        IReadOnlyDictionary<string, string?>? attributes = null,
        IReadOnlyList<XamlNode>? children = null,
        string? content = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Namespace = @namespace;
        Attributes = attributes ?? new Dictionary<string, string?>();
        Children = children ?? Array.Empty<XamlNode>();
        Content = content;
    }

    public string Name { get; }

    public string? Namespace { get; }

    public IReadOnlyDictionary<string, string?> Attributes { get; }

    public IReadOnlyList<XamlNode> Children { get; }

    public string? Content { get; }

    public XamlNode WithChildren(IReadOnlyList<XamlNode> children) => new(Name, Namespace, Attributes, children, Content);
}
