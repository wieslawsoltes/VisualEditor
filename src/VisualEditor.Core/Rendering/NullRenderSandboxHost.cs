namespace VisualEditor.Core.Rendering;

public sealed class NullRenderSandboxHost : IRenderSandboxHost
{
    public Task RenderAsync(string xaml, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public void Invalidate()
    {
    }
}
