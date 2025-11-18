using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.ResourceManager.Models;

namespace VisualEditor.ResourceManager.Services;

public sealed class ResourceDictionaryService
{
    private readonly IDocumentStore _documentStore;

    public ResourceDictionaryService(IDocumentStore documentStore)
    {
        _documentStore = documentStore;
    }

    public async Task EnsureResourceAsync(string documentPath, AssetDescriptor asset, CancellationToken cancellationToken = default)
    {
        var document = await _documentStore.LoadAsync(documentPath, cancellationToken).ConfigureAwait(false);
        // Placeholder: real implementation will inspect XAML and inject resource dictionaries.
        var updated = document.WithRoot(document.Root);
        await _documentStore.SaveAsync(updated, cancellationToken).ConfigureAwait(false);
    }
}
