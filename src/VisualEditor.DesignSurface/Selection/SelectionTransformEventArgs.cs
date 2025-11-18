using Avalonia;

namespace VisualEditor.DesignSurface.Selection;

public sealed class SelectionTransformEventArgs : EventArgs
{
    public SelectionTransformEventArgs(IReadOnlyCollection<string> selectedIds, Vector delta, bool isFinal, Vector totalDelta)
    {
        SelectedIds = selectedIds;
        Delta = delta;
        IsFinal = isFinal;
        TotalDelta = totalDelta;
    }

    public IReadOnlyCollection<string> SelectedIds { get; }

    public Vector Delta { get; }

    public bool IsFinal { get; }

    public Vector TotalDelta { get; }
}
