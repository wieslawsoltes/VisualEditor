using Avalonia;
using Avalonia.Input;
using VisualEditor.ComponentCatalog;
using VisualEditor.DesignSurface.Controls;
using VisualEditor.DesignSurface.DragDrop;
using VisualEditor.ResourceManager.Models;
using VisualEditor.ResourceManager.Services;

namespace VisualEditor.ResourceManager.DragDrop;

public sealed class AssetDropHandler : IDesignSurfaceDropHandler
{
    private readonly ResourceDictionaryService _resourceService;
    private readonly Func<AssetDescriptor, string> _xamlFactory;
    private readonly string _defaultDocumentPath;

    public AssetDropHandler(ResourceDictionaryService resourceService, Func<AssetDescriptor, string>? xamlFactory = null, string defaultDocumentPath = "")
    {
        _resourceService = resourceService;
        _xamlFactory = xamlFactory ?? DefaultXamlFactory;
        _defaultDocumentPath = defaultDocumentPath;
    }

    public bool CanHandle(DragEventArgs args)
    {
        return args.Data.Contains(AssetDragData.DataFormat);
    }

    public DropPreview CreatePreview(DesignSurfaceControl surface, DragEventArgs args)
    {
        if (!AssetDragData.TryGetDescriptor(args.Data, out var descriptor) || descriptor is null)
        {
            return new DropPreview(default);
        }

        var position = args.GetPosition(surface);
        var content = surface.ToContentPoint(position);
        var size = descriptor.Kind == AssetKind.Image ? new Size(200, 150) : new Size(160, 80);
        return new DropPreview(new Rect(content, size), descriptor);
    }

    public async Task HandleDropAsync(DesignSurfaceControl surface, DragEventArgs args, CancellationToken cancellationToken = default)
    {
        if (!AssetDragData.TryGetDescriptor(args.Data, out var descriptor) || descriptor is null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(_defaultDocumentPath))
        {
            await _resourceService.EnsureResourceAsync(_defaultDocumentPath, descriptor, cancellationToken).ConfigureAwait(false);
        }

        var position = surface.ToContentPoint(args.GetPosition(surface));
        var (node, insertionIndex) = surface.CalculateInsertion(position);

        var toolboxDescriptor = new ToolboxItemDescriptor(
            id: $"asset:{descriptor.Id}",
            displayName: descriptor.Name,
            category: "Assets",
            iconGlyph: descriptor.Kind.ToString(),
            defaultXaml: _xamlFactory(descriptor));

        surface.RaiseToolboxDrop(new ToolboxDropEventArgs(toolboxDescriptor, position, insertionIndex, node?.Id));
    }

    private static string DefaultXamlFactory(AssetDescriptor descriptor)
    {
        return descriptor.Kind switch
        {
            AssetKind.Image => $"<Image Source=\"{descriptor.RelativePath}\" Width=\"200\" Height=\"150\" />",
            AssetKind.Vector => $"<Path Data=\"{{StaticResource {descriptor.Id}}}\" />",
            AssetKind.Media => $"<MediaPlayerElement Source=\"{descriptor.RelativePath}\" />",
            _ => $"<ContentControl Content=\"{descriptor.Name}\" />"
        };
    }
}
