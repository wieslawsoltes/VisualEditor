using VisualEditor.DocumentModel.Xaml;
using VisualEditor.XamlEditing.Diagnostics;

namespace VisualEditor.XamlEditing.Validation;

public sealed class XamlValidationPipeline
{
    private readonly IEnumerable<IXamlDiagnosticsService> _diagnostics;

    public XamlValidationPipeline(IEnumerable<IXamlDiagnosticsService> diagnostics)
    {
        _diagnostics = diagnostics;
    }

    public IReadOnlyList<XamlDiagnostic> Validate(XamlDocument document)
    {
        var results = new List<XamlDiagnostic>();
        foreach (var service in _diagnostics)
        {
            results.AddRange(service.Analyze(document));
        }

        return results;
    }
}
