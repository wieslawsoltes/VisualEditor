namespace VisualEditor.BindingDesigner.Models;

public sealed record BindingExpressionValidationResult(bool IsValid, string Message)
{
    public static readonly BindingExpressionValidationResult Success = new(true, string.Empty);
}
