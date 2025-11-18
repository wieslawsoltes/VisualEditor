using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Sessions;

namespace VisualEditor.PreviewHost.HotReload;

public sealed class HotReloadSession : IDisposable
{
    private readonly IXamlEditSession _session;
    private readonly HotReloadBridge _bridge;

    public HotReloadSession(IXamlEditSession session, HotReloadBridge bridge)
    {
        _session = session;
        _bridge = bridge;
        _session.DocumentChanged += OnDocumentChanged;
    }

    private async void OnDocumentChanged(object? sender, XamlDocument document)
    {
        try
        {
            await _bridge.RenderAsync(document).ConfigureAwait(false);
        }
        catch
        {
            // TODO: add diagnostics logging pipeline.
        }
    }

    public void Dispose()
    {
        _session.DocumentChanged -= OnDocumentChanged;
        _session.Dispose();
    }
}
