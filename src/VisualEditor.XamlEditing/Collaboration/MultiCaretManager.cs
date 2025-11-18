using System;
using System.Collections.Generic;
using VisualEditor.Collaboration.Presence;
using VisualEditor.Collaboration.Presence.Models;
using VisualEditor.XamlEditing.Sessions;

namespace VisualEditor.XamlEditing.Collaboration;

public sealed class MultiCaretManager : IDisposable
{
    private readonly IPresenceService _presenceService;
    private readonly IXamlEditSession _session;

    public event EventHandler<PresenceChangedEventArgs>? CaretsChanged;

    public MultiCaretManager(IPresenceService presenceService, IXamlEditSession session)
    {
        _presenceService = presenceService;
        _session = session;
        _presenceService.PresenceChanged += OnPresenceChanged;
    }

    public IReadOnlyDictionary<string, PresenceSession> Sessions => _presenceService.Sessions;

    public void UpdateLocalCaret(string sessionId, string documentPath, int line, int column)
    {
        var session = new PresenceSession(sessionId, Environment.UserName, "#4CAF50", new PresenceCursor(documentPath, line, column), DateTimeOffset.UtcNow);
        _presenceService.UpdateSession(session);
    }

    private void OnPresenceChanged(object? sender, PresenceChangedEventArgs e)
    {
        CaretsChanged?.Invoke(this, e);
    }

    public void Dispose()
    {
        _presenceService.PresenceChanged -= OnPresenceChanged;
        _session.Dispose();
    }
}
