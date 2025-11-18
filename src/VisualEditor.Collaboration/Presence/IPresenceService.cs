using VisualEditor.Collaboration.Presence.Models;

namespace VisualEditor.Collaboration.Presence;

public interface IPresenceService
{
    event EventHandler<PresenceChangedEventArgs>? PresenceChanged;

    IReadOnlyDictionary<string, PresenceSession> Sessions { get; }

    void UpdateSession(PresenceSession session);

    void RemoveSession(string sessionId);
}
