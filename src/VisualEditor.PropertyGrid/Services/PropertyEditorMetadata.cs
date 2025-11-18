namespace VisualEditor.PropertyGrid.Services;

public sealed class PropertyEditorMetadata
{
    public PropertyEditorMetadata(string editorKey, Func<object?, object?>? coerce = null)
    {
        EditorKey = editorKey;
        Coerce = coerce ?? (value => value);
    }

    public string EditorKey { get; }

    public Func<object?, object?> Coerce { get; }
}
