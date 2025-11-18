using System.Xml.Linq;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Operations;

namespace VisualEditor.XamlEditing.Sessions;

internal sealed class XamlEditSession : IXamlEditSession
{
    private readonly IXamlDocumentSerializer _serializer;
    private readonly XDocument _document;
    private bool _disposed;

    public XamlEditSession(XamlDocument document, IXamlDocumentSerializer serializer)
    {
        Document = document ?? throw new ArgumentNullException(nameof(document));
        _serializer = serializer;
        _document = XDocument.Parse(_serializer.Serialize(Document), LoadOptions.PreserveWhitespace);
    }

    public XamlDocument Document { get; private set; }

    public event EventHandler<XamlDocument>? DocumentChanged;

    public async Task ApplyAsync(XamlEditOperation operation, CancellationToken cancellationToken = default)
    {
        if (operation is null)
        {
            throw new ArgumentNullException(nameof(operation));
        }

        ThrowIfDisposed();
        if (_document.Root is null)
        {
            throw new InvalidOperationException("Document root is missing.");
        }

        await operation.ApplyAsync(_document.Root).ConfigureAwait(false);
        var serialized = _document.ToString(SaveOptions.DisableFormatting);
        Document = _serializer.Deserialize(serialized, Document.FilePath);
        DocumentChanged?.Invoke(this, Document);
    }

    public void Dispose()
    {
        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(XamlEditSession));
        }
    }
}
