using Avalonia;
using VisualEditor.DesignSurface.Controls;
using VisualEditor.ResponsiveLayout.Models;
using VisualEditor.ResponsiveLayout.Services;

namespace VisualEditor.ResponsiveLayout.Extensions;

public static class ResponsiveDesignSurfaceExtensions
{
    public static IDisposable BindDevicePreview(this DesignSurfaceControl surface, DevicePreviewService previewService)
    {
        void Apply(DeviceProfile profile)
        {
            surface.SetDeviceFrame(new Size(profile.Width, profile.Height), profile.Scale);
        }

        Apply(previewService.Current);
        previewService.DeviceChanged += OnDeviceChanged;

        void OnDeviceChanged(object? sender, DeviceProfile profile)
        {
            Apply(profile);
        }

        return new Unsubscriber(() => previewService.DeviceChanged -= OnDeviceChanged);
    }

    public static IReadOnlyList<LayoutSuggestion> GetLayoutSuggestions(this DesignSurfaceControl surface, LayoutSuggestionService service)
        => service.Suggest(surface);

    private sealed class Unsubscriber : IDisposable
    {
        private readonly Action _unsubscribe;

        public Unsubscriber(Action unsubscribe)
        {
            _unsubscribe = unsubscribe;
        }

        public void Dispose()
        {
            _unsubscribe();
        }
    }
}
