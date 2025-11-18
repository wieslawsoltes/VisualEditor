using System.ComponentModel;

namespace VisualEditor.DocumentModel.Metadata;

/// <summary>
/// Reflection-based fallback provider that returns readable/writable CLR properties.
/// In later phases this will be replaced with Avalonia metadata requests.
/// </summary>
public sealed class ReflectionPropertySchemaProvider : IPropertySchemaProvider
{
    public PropertySchema[] GetProperties(Type controlType)
    {
        if (controlType is null)
        {
            throw new ArgumentNullException(nameof(controlType));
        }

        return TypeDescriptor.GetProperties(controlType).Cast<PropertyDescriptor>()
            .Select(p => new PropertySchema(
                p.Name,
                p.PropertyType,
                p.IsReadOnly,
                p.Category,
                p.Description,
                p.GetValue(null)))
            .ToArray();
    }
}
