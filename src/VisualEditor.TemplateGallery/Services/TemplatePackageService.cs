using System.Text.Json;
using VisualEditor.TemplateGallery.Models;

namespace VisualEditor.TemplateGallery.Services;

public sealed class TemplatePackageService
{
    public async Task ExportAsync(TemplatePackage package, Stream destination, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(package);
        using var writer = new StreamWriter(destination, leaveOpen: true);
        await writer.WriteAsync(payload.AsMemory(), cancellationToken).ConfigureAwait(false);
    }

    public async Task<TemplatePackage> ImportAsync(Stream source, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(source);
        var json = await reader.ReadToEndAsync().ConfigureAwait(false);
        var package = JsonSerializer.Deserialize<TemplatePackage>(json) ?? throw new InvalidOperationException("Invalid template package");
        return package;
    }
}
