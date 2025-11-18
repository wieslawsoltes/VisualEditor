using System.Text.RegularExpressions;
using VisualEditor.BindingDesigner.Models;

namespace VisualEditor.BindingDesigner.Services;

public sealed class BindingExpressionValidator
{
    private static readonly Regex PathRegex = new("^([a-zA-Z_][a-zA-Z0-9_]*)(\\.[a-zA-Z_][a-zA-Z0-9_]*)*$", RegexOptions.Compiled);

    public BindingExpressionValidationResult Validate(string? expression, BindingContextDescriptor context)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return new BindingExpressionValidationResult(false, "Binding expression cannot be empty.");
        }

        if (!PathRegex.IsMatch(expression))
        {
            return new BindingExpressionValidationResult(false, "Expression must be a dotted path (e.g., ViewModel.Property).");
        }

        var segments = expression.Split('.');
        if (!context.Properties.TryGetValue(segments[0], out var propertyType))
        {
            return new BindingExpressionValidationResult(false, $"Unknown property '{segments[0]}' on {context.ViewModelType.Name}.");
        }

        // For now we only validate the first segment; deeper validation will hook into Roslyn/XamlX services later.
        return BindingExpressionValidationResult.Success;
    }
}
