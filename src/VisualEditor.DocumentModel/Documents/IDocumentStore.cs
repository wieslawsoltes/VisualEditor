using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.DocumentModel.Documents;

public interface IDocumentStore
{
    ValueTask<XamlDocument> LoadAsync(string filePath, CancellationToken cancellationToken = default);

    ValueTask SaveAsync(XamlDocument document, CancellationToken cancellationToken = default);

    void Update(XamlDocument document);

    IReadOnlyCollection<XamlDocument> GetOpenDocuments();
}
