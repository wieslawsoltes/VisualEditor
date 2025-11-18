using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Language;
using VisualEditor.XamlEditing.Operations;
using VisualEditor.XamlEditing.Sessions;

namespace VisualEditor.XamlEditing.Sync;

/// <summary>
/// Coordinates updates between text editors and the visual canvas by diffing XAML documents
/// and applying operations through <see cref="IXamlEditSession"/> instances.
/// </summary>
public sealed class BidirectionalSyncService
{
    private readonly IDocumentStore _documentStore;
    private readonly IXamlEditingService _editingService;
    private readonly IXamlLanguageService _languageService;
    private readonly XamlDiffService _diffService;
    private readonly IXamlDocumentSerializer _serializer;

    public BidirectionalSyncService(
        IDocumentStore documentStore,
        IXamlEditingService editingService,
        IXamlLanguageService languageService,
        XamlDiffService diffService,
        IXamlDocumentSerializer serializer)
    {
        _documentStore = documentStore;
        _editingService = editingService;
        _languageService = languageService;
        _diffService = diffService;
        _serializer = serializer;
    }

    public async Task SynchronizeFromTextAsync(string filePath, string newXaml, CancellationToken cancellationToken = default)
    {
        var document = await _documentStore.LoadAsync(filePath, cancellationToken).ConfigureAwait(false);
        var updatedDocument = _serializer.Deserialize(newXaml, filePath);
        var diff = _diffService.Diff(document, updatedDocument);
        if (!diff.HasChanges)
        {
            return;
        }

        var session = _editingService.CreateSession(document);
        var operation = XamlEditOperation.FromAction("TextEdit", _ => { });
        // For now we simply update the document snapshot so downstream services can react.
        session.DocumentChanged += (_, __) => { };
        await session.ApplyAsync(operation, cancellationToken).ConfigureAwait(false);
        await _documentStore.SaveAsync(updatedDocument, cancellationToken).ConfigureAwait(false);
    }
}
