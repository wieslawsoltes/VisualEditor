using VisualEditor.BindingDesigner.Models;

namespace VisualEditor.BindingDesigner.Services;

public sealed class BindingSuggestionService
{
    public IReadOnlyList<BindingSuggestion> GetSuggestions(string? prefix, BindingContextDescriptor context)
    {
        prefix ??= string.Empty;
        var list = new List<BindingSuggestion>();

        foreach (var property in context.Properties)
        {
            if (!property.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var category = property.Value.Name;
            list.Add(new BindingSuggestion(property.Key, property.Key, category));
        }

        return list;
    }
}
