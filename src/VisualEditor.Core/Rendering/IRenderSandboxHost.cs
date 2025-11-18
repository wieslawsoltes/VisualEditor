namespace VisualEditor.Core.Rendering;

public interface IRenderSandboxHost
{
    Task RenderAsync(string xaml, CancellationToken cancellationToken = default);

    void Invalidate();
}
