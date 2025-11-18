using System.Diagnostics;

namespace VisualEditor.PreviewHost.Sandbox;

public sealed class PreviewProcessManager : IDisposable
{
    private Process? _process;

    public async Task EnsureProcessAsync(PreviewRuntimeOptions options, CancellationToken cancellationToken = default)
    {
        if (_process is { HasExited: false })
        {
            return;
        }

        if (!File.Exists(options.RuntimeAssemblyPath))
        {
            // Runtime not available yet; run in degraded mode.
            return;
        }

        var psi = new ProcessStartInfo
        {
            FileName = options.DotnetExecutable,
            Arguments = $"\"{options.RuntimeAssemblyPath}\"",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        _process = Process.Start(psi);
        if (_process is null)
        {
            throw new InvalidOperationException("Failed to launch preview runtime process.");
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(options.StartupTimeout);
        await Task.Delay(TimeSpan.FromMilliseconds(200), cts.Token).ConfigureAwait(false);
    }

    public Process? CurrentProcess => _process;

    public void Dispose()
    {
        if (_process is { HasExited: false })
        {
            try
            {
                _process.Kill(entireProcessTree: true);
            }
            catch
            {
            }
        }

        _process?.Dispose();
    }
}
