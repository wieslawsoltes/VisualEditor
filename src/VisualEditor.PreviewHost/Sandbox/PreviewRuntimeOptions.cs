namespace VisualEditor.PreviewHost.Sandbox;

public sealed class PreviewRuntimeOptions
{
    public string DotnetExecutable { get; set; } = "dotnet";

    public string RuntimeAssemblyPath { get; set; } = "VisualEditor.PreviewRuntime.dll";

    public TimeSpan StartupTimeout { get; set; } = TimeSpan.FromSeconds(5);
}
