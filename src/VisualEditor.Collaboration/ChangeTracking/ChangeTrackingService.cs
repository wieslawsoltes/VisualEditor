using System;
using System.Collections.Generic;

namespace VisualEditor.Collaboration.ChangeTracking;

public sealed class ChangeTrackingService
{
    private readonly List<ChangeRecord> _records = new();

    public IReadOnlyList<ChangeRecord> Records => _records;

    public void RecordChange(string author, string description, string documentPath)
    {
        _records.Add(new ChangeRecord(DateTimeOffset.UtcNow, author, description, documentPath));
    }
}
