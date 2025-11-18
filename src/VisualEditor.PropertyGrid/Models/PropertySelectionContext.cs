namespace VisualEditor.PropertyGrid.Models;

public sealed class PropertySelectionContext
{
    public PropertySelectionContext(Type targetType, IReadOnlyList<IPropertyValueAccessor> accessors)
    {
        TargetType = targetType ?? throw new ArgumentNullException(nameof(targetType));
        Accessors = accessors ?? throw new ArgumentNullException(nameof(accessors));
        if (accessors.Count == 0)
        {
            throw new ArgumentException("At least one accessor is required", nameof(accessors));
        }
    }

    public Type TargetType { get; }

    public IReadOnlyList<IPropertyValueAccessor> Accessors { get; }
}
