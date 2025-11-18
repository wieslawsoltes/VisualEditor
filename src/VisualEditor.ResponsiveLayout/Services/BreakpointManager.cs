using VisualEditor.ResponsiveLayout.Models;

namespace VisualEditor.ResponsiveLayout.Services;

public sealed class BreakpointManager
{
    private readonly List<BreakpointProfile> _profiles = new();

    public BreakpointManager()
    {
        _profiles.Add(new BreakpointProfile("Mobile", 0, 640, new[]
        {
            new DeviceProfile("Pixel 8", 412, 915, DeviceOrientation.Portrait, 0.6),
            new DeviceProfile("iPhone 15", 390, 844, DeviceOrientation.Portrait, 0.6)
        }));
        _profiles.Add(new BreakpointProfile("Tablet", 641, 1024, new[]
        {
            new DeviceProfile("iPad", 768, 1024, DeviceOrientation.Portrait, 0.5)
        }));
        _profiles.Add(new BreakpointProfile("Desktop", 1025, double.MaxValue, new[]
        {
            new DeviceProfile("1440p", 1440, 900, DeviceOrientation.Landscape, 0.4)
        }));
    }

    public IReadOnlyList<BreakpointProfile> Profiles => _profiles;

    public BreakpointProfile GetProfile(double width)
        => _profiles.FirstOrDefault(p => width >= p.MinWidth && width <= p.MaxWidth) ?? _profiles.Last();
}
