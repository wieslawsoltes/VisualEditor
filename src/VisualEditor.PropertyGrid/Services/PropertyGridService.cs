using VisualEditor.Core.UndoRedo;
using VisualEditor.DocumentModel.Metadata;
using VisualEditor.PropertyGrid.Models;
using VisualEditor.PropertyGrid.ViewModels;

namespace VisualEditor.PropertyGrid.Services;

public sealed class PropertyGridService
{
    private readonly IPropertySchemaProvider _schemaProvider;
    private readonly PropertyEditorResolver _editorResolver;
    private readonly IUndoRedoService _undoRedoService;

    public PropertyGridService(
        IPropertySchemaProvider schemaProvider,
        PropertyEditorResolver editorResolver,
        IUndoRedoService undoRedoService)
    {
        _schemaProvider = schemaProvider;
        _editorResolver = editorResolver;
        _undoRedoService = undoRedoService;
    }

    public IReadOnlyList<PropertyGroupViewModel> Build(PropertySelectionContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        var schemas = _schemaProvider.GetProperties(context.TargetType);
        var grouped = new Dictionary<string, List<PropertyEntryViewModel>>(StringComparer.OrdinalIgnoreCase);

        foreach (var schema in schemas.OrderBy(p => p.Name))
        {
            var metadata = _editorResolver.Resolve(schema);
            var entry = new PropertyEntryViewModel(
                schema,
                context.Accessors,
                metadata.EditorKey,
                metadata.Coerce,
                null,
                _undoRedoService);

            var category = entry.Category;
            if (!grouped.TryGetValue(category, out var list))
            {
                list = new List<PropertyEntryViewModel>();
                grouped[category] = list;
            }

            list.Add(entry);
        }

        return grouped
            .OrderBy(pair => pair.Key)
            .Select(pair => new PropertyGroupViewModel(pair.Key, pair.Value))
            .ToArray();
    }
}
