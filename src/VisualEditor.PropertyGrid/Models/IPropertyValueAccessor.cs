using VisualEditor.DocumentModel.Metadata;

namespace VisualEditor.PropertyGrid.Models;

public interface IPropertyValueAccessor
{
    Type TargetType { get; }

    object? GetValue(PropertySchema schema);

    void SetValue(PropertySchema schema, object? value);
}
