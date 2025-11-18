using VisualEditor.ResponsiveLayout.Models;

namespace VisualEditor.ResponsiveLayout.Services;

public sealed class DevicePreviewService
{
    private DeviceProfile _current;

    public event EventHandler<DeviceProfile>? DeviceChanged;

    public DevicePreviewService(BreakpointManager manager)
    {
        _current = manager.Profiles.First().Devices.First();
    }

    public DeviceProfile Current => _current;

    public void SetDevice(DeviceProfile profile)
    {
        _current = profile;
        DeviceChanged?.Invoke(this, profile);
    }
}
