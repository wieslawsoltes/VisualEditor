using VisualEditor.Core.UndoRedo;
using VisualEditor.DocumentModel.Metadata;
using VisualEditor.PropertyGrid.Models;

namespace VisualEditor.PropertyGrid.Services;

public sealed class PropertyEditCommand : IUndoableCommand
{
    private readonly PropertySchema _schema;
    private readonly IReadOnlyList<IPropertyValueAccessor> _accessors;
    private readonly object?[] _beforeValues;
    private readonly object? _afterValue;
    private readonly Action<object?> _apply;
    private readonly Action _refresh;

    public PropertyEditCommand(
        PropertySchema schema,
        IReadOnlyList<IPropertyValueAccessor> accessors,
        object?[] beforeValues,
        object? afterValue,
        Action<object?> apply,
        Action refresh)
    {
        _schema = schema;
        _accessors = accessors;
        _beforeValues = beforeValues;
        _afterValue = afterValue;
        _apply = apply;
        _refresh = refresh;
    }

    public string Description => $"Edit {_schema.Name}";

    public void Execute()
    {
        ApplyValue(_afterValue);
    }

    public void Undo()
    {
        for (var i = 0; i < _accessors.Count; i++)
        {
            _accessors[i].SetValue(_schema, _beforeValues[i]);
        }

        _refresh();
    }

    private void ApplyValue(object? value)
    {
        _apply(value);
    }
}
