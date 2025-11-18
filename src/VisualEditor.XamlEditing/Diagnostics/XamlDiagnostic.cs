namespace VisualEditor.XamlEditing.Diagnostics;

public sealed record XamlDiagnostic(string Message, XamlDiagnosticSeverity Severity, int? Line = null, int? Column = null);

public enum XamlDiagnosticSeverity
{
    Info,
    Warning,
    Error
}
