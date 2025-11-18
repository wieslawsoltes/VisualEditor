using System;
using System.Collections.Generic;
using VisualEditor.Collaboration.Presence.Models;

namespace VisualEditor.Collaboration.Presence;

public sealed class PresenceService : IPresenceService
{
    private readonly Dictionary<string, PresenceSession> _sessions = new(StringComparer.Ordinal);

    public event EventHandler<PresenceChangedEventArgs>? PresenceChanged;

    public IReadOnlyDictionary<string, PresenceSession> Sessions => _sessions;

    public void UpdateSession(PresenceSession session)
    {
        _sessions[session.SessionId] = session with { LastSeen = DateTimeOffset.UtcNow };
        OnPresenceChanged();
    }

    public void RemoveSession(string sessionId)
    {
        if (_sessions.Remove(sessionId))
        {
            OnPresenceChanged();
        }
    }

    private void OnPresenceChanged()
    {
        PresenceChanged?.Invoke(this, new PresenceChangedEventArgs(new Dictionary<string, PresenceSession>(_sessions)));
    }
}
