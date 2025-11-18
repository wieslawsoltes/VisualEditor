namespace VisualEditor.ResponsiveLayout.Models;

public sealed record BreakpointProfile(string Name, double MinWidth, double MaxWidth, IReadOnlyList<DeviceProfile> Devices);
