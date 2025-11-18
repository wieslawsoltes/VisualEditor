using System.Collections.Concurrent;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.DocumentModel.Documents;

public sealed class InMemoryDocumentStore : IDocumentStore
{
    private readonly ConcurrentDictionary<string, XamlDocument> _documents = new(StringComparer.OrdinalIgnoreCase);
    private readonly IXamlDocumentSerializer _serializer;

    public InMemoryDocumentStore(IXamlDocumentSerializer serializer)
    {
        _serializer = serializer;
    }

    public IReadOnlyCollection<XamlDocument> GetOpenDocuments() => _documents.Values.ToArray();

    public ValueTask<XamlDocument> LoadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!_documents.TryGetValue(filePath, out var document))
        {
            var xaml = File.ReadAllText(filePath);
            document = _serializer.Deserialize(xaml, filePath);
            _documents[filePath] = document;
        }

        return ValueTask.FromResult(document);
    }

    public ValueTask SaveAsync(XamlDocument document, CancellationToken cancellationToken = default)
    {
        var xaml = _serializer.Serialize(document);
        File.WriteAllText(document.FilePath, xaml);
        _documents[document.FilePath] = document;
        return ValueTask.CompletedTask;
    }

    public void Update(XamlDocument document)
    {
        _documents[document.FilePath] = document;
    }
}
