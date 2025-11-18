namespace VisualEditor.DocumentModel.Xaml;

/// <summary>
/// Represents a design-time XAML document with versioning metadata.
/// </summary>
public sealed class XamlDocument
{
    public XamlDocument(string filePath, XamlNode root, int version = 0)
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        Root = root ?? throw new ArgumentNullException(nameof(root));
        Version = version;
    }

    public string FilePath { get; }

    public XamlNode Root { get; }

    public int Version { get; }

    public XamlDocument WithRoot(XamlNode root) => new(FilePath, root, Version + 1);
}
