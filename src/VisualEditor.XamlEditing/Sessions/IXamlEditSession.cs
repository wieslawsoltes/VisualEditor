using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Operations;

namespace VisualEditor.XamlEditing.Sessions;

public interface IXamlEditSession : IDisposable
{
    XamlDocument Document { get; }

    event EventHandler<XamlDocument> DocumentChanged;

    Task ApplyAsync(XamlEditOperation operation, CancellationToken cancellationToken = default);
}
