namespace VisualEditor.DocumentModel.Xaml;

public interface IXamlDocumentSerializer
{
    XamlDocument Deserialize(string xaml, string filePath);

    string Serialize(XamlDocument document);
}
