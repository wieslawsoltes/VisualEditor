using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Diagnostics;

public sealed class NullXamlDiagnosticsService : IXamlDiagnosticsService
{
    public static readonly IXamlDiagnosticsService Instance = new NullXamlDiagnosticsService();

    private NullXamlDiagnosticsService()
    {
    }

    public IReadOnlyList<XamlDiagnostic> Analyze(XamlDocument document)
        => Array.Empty<XamlDiagnostic>();
}
