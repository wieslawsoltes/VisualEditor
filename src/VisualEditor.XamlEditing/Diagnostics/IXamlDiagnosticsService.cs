using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Diagnostics;

public interface IXamlDiagnosticsService
{
    IReadOnlyList<XamlDiagnostic> Analyze(XamlDocument document);
}
