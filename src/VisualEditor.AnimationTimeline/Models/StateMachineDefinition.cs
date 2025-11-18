namespace VisualEditor.AnimationTimeline.Models;

public sealed class StateMachineDefinition
{
    private readonly Dictionary<string, TimelineState> _states = new(StringComparer.OrdinalIgnoreCase);

    public string Name { get; }

    public StateMachineDefinition(string name)
    {
        Name = name;
    }

    public IReadOnlyDictionary<string, TimelineState> States => _states;

    public void AddState(TimelineState state)
    {
        _states[state.Name] = state;
    }
}

public sealed class TimelineState
{
    public TimelineState(string name, IReadOnlyList<TimelineTrack> tracks)
    {
        Name = name;
        Tracks = tracks;
    }

    public string Name { get; }

    public IReadOnlyList<TimelineTrack> Tracks { get; }

    public Dictionary<string, string> Transitions { get; } = new(StringComparer.OrdinalIgnoreCase);
}
