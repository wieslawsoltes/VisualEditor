namespace VisualEditor.AnimationTimeline.Models;

public sealed record TimelineKeyframe(double Time, string Property, object? Value, string Easing = "Linear");
