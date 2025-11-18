using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Sessions;

public sealed class XamlEditingService : IXamlEditingService
{
    private readonly IXamlDocumentSerializer _serializer;

    public XamlEditingService(IXamlDocumentSerializer serializer)
    {
        _serializer = serializer;
    }

    public IXamlEditSession CreateSession(XamlDocument document)
    {
        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        return new XamlEditSession(document, _serializer);
    }
}
