using VisualEditor.DesignSurface.Controls;
using VisualEditor.ResponsiveLayout.Models;

namespace VisualEditor.ResponsiveLayout.Services;

public sealed class LayoutSuggestionService
{
    public IReadOnlyList<LayoutSuggestion> Suggest(DesignSurfaceControl surface)
    {
        var suggestions = new List<LayoutSuggestion>();
        foreach (var node in surface.Nodes)
        {
            if (node.Bounds.Width > surface.Bounds.Width * 0.9)
            {
                suggestions.Add(new LayoutSuggestion(node.Id, "Consider wrapping in ScrollViewer", new Dictionary<string, string>
                {
                    ["Parent"] = "ScrollViewer"
                }));
            }
        }

        return suggestions;
    }
}
