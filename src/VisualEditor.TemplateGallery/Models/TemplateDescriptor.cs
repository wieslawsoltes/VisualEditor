namespace VisualEditor.TemplateGallery.Models;

public sealed record TemplateDescriptor(
    string Id,
    string Name,
    string Category,
    string PreviewImage,
    string Description,
    string EntryFile,
    IReadOnlyDictionary<string, string> Metadata);
