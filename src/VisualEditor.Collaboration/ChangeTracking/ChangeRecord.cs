using System;

namespace VisualEditor.Collaboration.ChangeTracking;

public sealed record ChangeRecord(
    DateTimeOffset Timestamp,
    string Author,
    string Description,
    string DocumentPath);
