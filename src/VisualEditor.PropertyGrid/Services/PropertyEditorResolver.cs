using System.ComponentModel;
using VisualEditor.DocumentModel.Metadata;

namespace VisualEditor.PropertyGrid.Services;

public sealed class PropertyEditorResolver
{
    public PropertyEditorMetadata Resolve(PropertySchema schema)
    {
        if (schema is null)
        {
            throw new ArgumentNullException(nameof(schema));
        }

        var type = schema.PropertyType;
        if (type == typeof(bool))
        {
            return new PropertyEditorMetadata("Toggle");
        }

        if (type.IsEnum)
        {
            return new PropertyEditorMetadata("Enum");
        }

        if (IsNumeric(type))
        {
            return new PropertyEditorMetadata("Numeric", value => ConvertTo(type, value));
        }

        if (type == typeof(string))
        {
            return new PropertyEditorMetadata("Text");
        }

        if (type == typeof(TimeSpan))
        {
            return new PropertyEditorMetadata("TimeSpan", value => ConvertTo(type, value));
        }

        return new PropertyEditorMetadata("Default");
    }

    private static bool IsNumeric(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type == typeof(int) || type == typeof(double) || type == typeof(float) ||
               type == typeof(decimal) || type == typeof(long) || type == typeof(short);
    }

    private static object? ConvertTo(Type type, object? value)
    {
        if (value is null)
        {
            return null;
        }

        var converter = TypeDescriptor.GetConverter(type);
        if (converter is null || !converter.CanConvertFrom(value.GetType()))
        {
            return value;
        }

        return converter.ConvertFrom(value);
    }
}
