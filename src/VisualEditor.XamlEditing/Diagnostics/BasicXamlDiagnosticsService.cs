using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Diagnostics;

public sealed class BasicXamlDiagnosticsService : IXamlDiagnosticsService
{
    public IReadOnlyList<XamlDiagnostic> Analyze(XamlDocument document)
    {
        var diagnostics = new List<XamlDiagnostic>();
        ValidateNode(document.Root, diagnostics, line: 1);
        return diagnostics;
    }

    private void ValidateNode(XamlNode node, IList<XamlDiagnostic> diagnostics, int line)
    {
        if (node.Name.Contains(" "))
        {
            diagnostics.Add(new XamlDiagnostic($"Element '{node.Name}' contains whitespace.", XamlDiagnosticSeverity.Warning, line));
        }

        foreach (var attribute in node.Attributes)
        {
            if (string.IsNullOrWhiteSpace(attribute.Value))
            {
                diagnostics.Add(new XamlDiagnostic($"Attribute '{attribute.Key}' on '{node.Name}' is empty.", XamlDiagnosticSeverity.Info, line));
            }
        }

        foreach (var child in node.Children)
        {
            ValidateNode(child, diagnostics, line + 1);
        }
    }
}
