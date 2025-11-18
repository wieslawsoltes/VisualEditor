using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Sessions;

public interface IXamlEditingService
{
    IXamlEditSession CreateSession(XamlDocument document);
}
