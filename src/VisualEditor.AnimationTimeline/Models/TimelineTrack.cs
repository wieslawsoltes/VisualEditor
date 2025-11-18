namespace VisualEditor.AnimationTimeline.Models;

public sealed class TimelineTrack
{
    public TimelineTrack(string nodeId, string property)
    {
        NodeId = nodeId;
        Property = property;
    }

    public string NodeId { get; }

    public string Property { get; }

    public List<TimelineKeyframe> Keyframes { get; } = new();

    public void AddKeyframe(TimelineKeyframe keyframe)
    {
        Keyframes.Add(keyframe);
        Keyframes.Sort((a, b) => a.Time.CompareTo(b.Time));
    }
}
