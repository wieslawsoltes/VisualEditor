namespace VisualEditor.DocumentModel.Metadata;

public sealed record PropertySchema(
    string Name,
    Type PropertyType,
    bool IsReadOnly,
    string? Category = null,
    string? Description = null,
    object? DefaultValue = null);
