using System;
using VisualEditor.Collaboration.ChangeTracking;
using VisualEditor.XamlEditing.Sessions;
using VisualEditor.XamlEditing.Operations;

namespace VisualEditor.XamlEditing.Collaboration;

public sealed class ChangeHistoryBridge : IDisposable
{
    private readonly ChangeTrackingService _changeTracking;
    private readonly IXamlEditSession _session;
    private readonly string _documentPath;

    public ChangeHistoryBridge(ChangeTrackingService changeTracking, IXamlEditSession session, string documentPath)
    {
        _changeTracking = changeTracking;
        _session = session;
        _documentPath = documentPath;
        _session.DocumentChanged += OnDocumentChanged;
    }

    private void OnDocumentChanged(object? sender, DocumentModel.Xaml.XamlDocument document)
    {
        _changeTracking.RecordChange(Environment.UserName, "XAML updated", _documentPath);
    }

    public void Dispose()
    {
        _session.DocumentChanged -= OnDocumentChanged;
    }
}
