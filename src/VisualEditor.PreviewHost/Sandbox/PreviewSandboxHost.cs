using System.Threading.Channels;
using VisualEditor.Core.Rendering;
using VisualEditor.DesignSurface.Tree;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.PreviewHost.Tree;

namespace VisualEditor.PreviewHost.Sandbox;

public sealed class PreviewSandboxHost : IRenderSandboxHost, IDisposable
{
    private readonly PreviewProcessManager _processManager;
    private readonly PreviewRuntimeOptions _options;
    private readonly IXamlDocumentSerializer _serializer;
    private readonly IDesignTreeMirror _treeMirror;
    private readonly DesignTreeBuilder _treeBuilder = new();
    private readonly Channel<string> _renderQueue = Channel.CreateUnbounded<string>();
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _runner;

    public PreviewSandboxHost(
        PreviewProcessManager processManager,
        PreviewRuntimeOptions options,
        IXamlDocumentSerializer serializer,
        IDesignTreeMirror treeMirror)
    {
        _processManager = processManager;
        _options = options;
        _serializer = serializer;
        _treeMirror = treeMirror;
        _runner = Task.Run(ProcessQueueAsync);
    }

    public Task RenderAsync(string xaml, CancellationToken cancellationToken = default)
    {
        if (xaml is null)
        {
            throw new ArgumentNullException(nameof(xaml));
        }

        return _renderQueue.Writer.WriteAsync(xaml, cancellationToken).AsTask();
    }

    public void Invalidate()
    {
        _treeMirror.Update(Array.Empty<DesignTreeNode>());
    }

    private async Task ProcessQueueAsync()
    {
        await foreach (var xaml in _renderQueue.Reader.ReadAllAsync(_cts.Token))
        {
            try
            {
                await _processManager.EnsureProcessAsync(_options, _cts.Token).ConfigureAwait(false);
                var document = _serializer.Deserialize(xaml, "__preview__.axaml");
                var nodes = _treeBuilder.Build(document);
                _treeMirror.Update(nodes);
            }
            catch
            {
                // Swallow errors for now; diagnostics will be plugged in later.
            }
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _renderQueue.Writer.TryComplete();
        _runner.Wait(TimeSpan.FromSeconds(1));
        _processManager.Dispose();
        _cts.Dispose();
    }
}
