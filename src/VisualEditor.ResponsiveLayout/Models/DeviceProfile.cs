namespace VisualEditor.ResponsiveLayout.Models;

public sealed record DeviceProfile(string Name, double Width, double Height, DeviceOrientation Orientation, double Scale = 1.0);

public enum DeviceOrientation
{
    Portrait,
    Landscape
}
