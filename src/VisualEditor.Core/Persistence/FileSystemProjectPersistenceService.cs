using System.Text.Json;

namespace VisualEditor.Core.Persistence;

public sealed class FileSystemProjectPersistenceService : IProjectPersistenceService
{
    private const string MetadataFileName = ".visualeditor";

    public async Task SaveMetadataAsync(string projectPath, ProjectMetadata metadata, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(projectPath))
        {
            throw new ArgumentException("Project path cannot be null", nameof(projectPath));
        }

        var fullPath = Path.Combine(projectPath, MetadataFileName);
        Directory.CreateDirectory(projectPath);
        await using var stream = File.Create(fullPath);
        await JsonSerializer.SerializeAsync(stream, metadata, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public async Task<ProjectMetadata?> LoadMetadataAsync(string projectPath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(projectPath, MetadataFileName);
        if (!File.Exists(fullPath))
        {
            return null;
        }

        await using var stream = File.OpenRead(fullPath);
        return await JsonSerializer.DeserializeAsync<ProjectMetadata>(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
