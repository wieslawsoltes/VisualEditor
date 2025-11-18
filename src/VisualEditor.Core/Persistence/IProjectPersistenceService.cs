namespace VisualEditor.Core.Persistence;

public interface IProjectPersistenceService
{
    Task SaveMetadataAsync(string projectPath, ProjectMetadata metadata, CancellationToken cancellationToken = default);

    Task<ProjectMetadata?> LoadMetadataAsync(string projectPath, CancellationToken cancellationToken = default);
}
