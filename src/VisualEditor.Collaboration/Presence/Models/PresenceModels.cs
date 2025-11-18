using System;
using System.Collections.Generic;

namespace VisualEditor.Collaboration.Presence.Models;

public sealed record PresenceSession(
    string SessionId,
    string UserName,
    string ColorHex,
    PresenceCursor? Cursor,
    DateTimeOffset LastSeen);

public sealed record PresenceCursor(string DocumentPath, int Line, int Column);

public sealed class PresenceChangedEventArgs : EventArgs
{
    public PresenceChangedEventArgs(IReadOnlyDictionary<string, PresenceSession> sessions)
    {
        Sessions = sessions;
    }

    public IReadOnlyDictionary<string, PresenceSession> Sessions { get; }
}
