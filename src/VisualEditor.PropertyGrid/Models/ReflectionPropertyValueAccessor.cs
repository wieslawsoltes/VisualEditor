using System.Reflection;
using VisualEditor.DocumentModel.Metadata;

namespace VisualEditor.PropertyGrid.Models;

public sealed class ReflectionPropertyValueAccessor : IPropertyValueAccessor
{
    private readonly object _instance;

    public ReflectionPropertyValueAccessor(object instance)
    {
        _instance = instance ?? throw new ArgumentNullException(nameof(instance));
        TargetType = instance.GetType();
    }

    public Type TargetType { get; }

    public object? GetValue(PropertySchema schema)
    {
        var property = ResolveProperty(schema);
        return property?.GetValue(_instance);
    }

    public void SetValue(PropertySchema schema, object? value)
    {
        var property = ResolveProperty(schema);
        if (property is null || !property.CanWrite)
        {
            return;
        }

        property.SetValue(_instance, value);
    }

    private PropertyInfo? ResolveProperty(PropertySchema schema)
    {
        return TargetType.GetProperty(schema.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }
}
