namespace VisualEditor.Core.Persistence;

public sealed record ProjectMetadata
{
    public string ProjectName { get; init; } = string.Empty;

    public string? Description { get; init; }

    public Dictionary<string, string> Properties { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;

    public static ProjectMetadata Create(string projectName, string? description = null, IReadOnlyDictionary<string, string>? properties = null)
    {
        return new ProjectMetadata
        {
            ProjectName = projectName,
            Description = description,
            Properties = properties?.ToDictionary(kvp => kvp.Key, kvp => kvp.Value, StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }
}
