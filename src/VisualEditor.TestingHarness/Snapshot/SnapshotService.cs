using System.Linq;
using System.Text.Json;
using VisualEditor.DesignSurface.Controls;
using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.TestingHarness.Snapshot;

public sealed class SnapshotService
{
    private readonly IDocumentStore _documentStore;

    public SnapshotService(IDocumentStore documentStore)
    {
        _documentStore = documentStore;
    }

    public async Task CaptureAsync(string documentPath, DesignSurfaceControl surface, Stream destination, CancellationToken cancellationToken = default)
    {
        var document = await _documentStore.LoadAsync(documentPath, cancellationToken).ConfigureAwait(false);
        var payload = new
        {
            Document = document.FilePath,
            Nodes = surface.Nodes.Select(n => new
            {
                n.Id,
                n.Bounds,
                n.TypeName,
                n.IsSelected
            })
        };

        await JsonSerializer.SerializeAsync(destination, payload, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
