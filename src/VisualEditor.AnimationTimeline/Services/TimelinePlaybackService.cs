using System.Linq;
using VisualEditor.AnimationTimeline.Models;
using VisualEditor.DesignSurface.Controls;

namespace VisualEditor.AnimationTimeline.Services;

public sealed class TimelinePlaybackService
{
    private TimelineState? _currentState;
    private double _time;

    public event EventHandler<double>? TimeChanged;
    public event EventHandler<string>? StateChanged;

    public void SetState(DesignSurfaceControl surface, TimelineState state)
    {
        _currentState = state;
        _time = 0;
        StateChanged?.Invoke(this, state.Name);
        ApplyStateAtTime(surface, state, _time);
    }

    public void Seek(DesignSurfaceControl surface, double time)
    {
        if (_currentState is null)
        {
            return;
        }

        _time = time;
        ApplyStateAtTime(surface, _currentState, time);
        TimeChanged?.Invoke(this, time);
    }

    private void ApplyStateAtTime(DesignSurfaceControl surface, TimelineState state, double time)
    {
        foreach (var track in state.Tracks)
        {
            var keyframe = track.Keyframes.LastOrDefault(k => k.Time <= time) ?? track.Keyframes.FirstOrDefault();
            if (keyframe is null)
            {
                continue;
            }

            var node = surface.Nodes.FirstOrDefault(n => n.Id == track.NodeId);
            if (node is null)
            {
                continue;
            }

            // Placeholder: actual implementation will update the design surface via bindings.
        }
    }
}
