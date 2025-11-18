using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Sessions;
using VisualEditor.Core.Rendering;

namespace VisualEditor.PreviewHost.HotReload;

public sealed class HotReloadBridge
{
    private readonly IXamlDocumentSerializer _serializer;
    private readonly IRenderSandboxHost _sandboxHost;
    private readonly Dictionary<string, string> _snapshots = new(StringComparer.OrdinalIgnoreCase);

    public HotReloadBridge(IXamlDocumentSerializer serializer, IRenderSandboxHost sandboxHost)
    {
        _serializer = serializer;
        _sandboxHost = sandboxHost;
    }

    public async Task RenderAsync(XamlDocument document, CancellationToken cancellationToken = default)
    {
        var serialized = _serializer.Serialize(document);
        if (_snapshots.TryGetValue(document.FilePath, out var snapshot) && snapshot == serialized)
        {
            return;
        }

        _snapshots[document.FilePath] = serialized;
        await _sandboxHost.RenderAsync(serialized, cancellationToken).ConfigureAwait(false);
    }
}
