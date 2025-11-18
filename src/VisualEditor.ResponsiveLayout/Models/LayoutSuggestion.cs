namespace VisualEditor.ResponsiveLayout.Models;

public sealed record LayoutSuggestion(string TargetNodeId, string Description, IReadOnlyDictionary<string, string> Constraints);
