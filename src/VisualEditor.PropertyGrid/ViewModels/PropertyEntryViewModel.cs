using System.ComponentModel;
using VisualEditor.Core.MVVM;
using VisualEditor.DocumentModel.Metadata;
using VisualEditor.PropertyGrid.Models;
using VisualEditor.PropertyGrid.Services;

namespace VisualEditor.PropertyGrid.ViewModels;

public sealed class PropertyEntryViewModel : ViewModelBase
{
    private readonly PropertySchema _schema;
    private readonly IReadOnlyList<IPropertyValueAccessor> _accessors;
    private readonly Func<object?, object?> _coerce;
    private readonly Action<object?> _onValueCommitted;
    private readonly VisualEditor.Core.UndoRedo.IUndoRedoService? _undoRedoService;
    private object? _value;
    private bool _hasMultipleValues;

    public PropertyEntryViewModel(
        PropertySchema schema,
        IReadOnlyList<IPropertyValueAccessor> accessors,
        string editorKey,
        Func<object?, object?>? coerce = null,
        Action<object?>? onValueCommitted = null,
        VisualEditor.Core.UndoRedo.IUndoRedoService? undoRedoService = null)
    {
        _schema = schema ?? throw new ArgumentNullException(nameof(schema));
        _accessors = accessors ?? throw new ArgumentNullException(nameof(accessors));
        EditorKey = editorKey;
        _coerce = coerce ?? (v => v);
        _onValueCommitted = onValueCommitted ?? (_ => { });
        _undoRedoService = undoRedoService;
        RefreshValue();
    }

    public string Name => _schema.Name;

    public string DisplayName => _schema.Name;

    public string Category => string.IsNullOrWhiteSpace(_schema.Category) ? "Common" : _schema.Category!;

    public string? Description => _schema.Description;

    public bool IsReadOnly => _schema.IsReadOnly;

    public Type PropertyType => _schema.PropertyType;

    public string EditorKey { get; }

    public bool HasMultipleValues
    {
        get => _hasMultipleValues;
        private set => SetProperty(ref _hasMultipleValues, value);
    }

    public object? Value
    {
        get => _value;
        set
        {
            if (IsReadOnly)
            {
                return;
            }

            var coerced = _coerce(value);
            if (SetProperty(ref _value, coerced))
            {
                CommitValue(coerced);
            }
        }
    }

    public void RefreshValue()
    {
        var values = _accessors.Select(a => a.GetValue(_schema)).ToArray();
        var first = values.FirstOrDefault();
        _value = first;
        HasMultipleValues = values.Any(v => !Equals(v, first));
        OnPropertyChanged(nameof(Value));
    }

    private void CommitValue(object? value)
    {
        if (_undoRedoService is null)
        {
            ApplyValue(value);
            return;
        }

        var before = _accessors.Select(a => a.GetValue(_schema)).ToArray();
        var command = new PropertyEditCommand(_schema, _accessors, before, value, ApplyValue, RefreshValue);
        _undoRedoService.Execute(command);
    }

    private void ApplyValue(object? value)
    {
        foreach (var accessor in _accessors)
        {
            accessor.SetValue(_schema, value);
        }

        _value = value;
        HasMultipleValues = false;
        OnPropertyChanged(nameof(Value));
        _onValueCommitted(value);
    }
}
