using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Sessions;

namespace VisualEditor.PreviewHost.HotReload;

public sealed class HotReloadSessionFactory
{
    private readonly IXamlEditingService _editingService;
    private readonly HotReloadBridge _bridge;

    public HotReloadSessionFactory(IXamlEditingService editingService, HotReloadBridge bridge)
    {
        _editingService = editingService;
        _bridge = bridge;
    }

    public HotReloadSession Create(XamlDocument document)
    {
        var session = _editingService.CreateSession(document);
        return new HotReloadSession(session, _bridge);
    }
}
