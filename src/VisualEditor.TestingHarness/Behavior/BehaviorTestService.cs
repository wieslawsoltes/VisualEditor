using System.Text.Json;
using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.TestingHarness.Behavior;

public sealed class BehaviorTestService
{
    private readonly IDocumentStore _documentStore;

    public BehaviorTestService(IDocumentStore documentStore)
    {
        _documentStore = documentStore;
    }

    public async Task<bool> ValidateAsync(string documentPath, Func<XamlDocument, bool> assertion, CancellationToken cancellationToken = default)
    {
        var document = await _documentStore.LoadAsync(documentPath, cancellationToken).ConfigureAwait(false);
        return assertion(document);
    }

    public async Task ExportResultsAsync(string documentPath, bool passed, Stream destination, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            Document = documentPath,
            Passed = passed,
            Timestamp = DateTimeOffset.UtcNow
        };

        await JsonSerializer.SerializeAsync(destination, payload, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
