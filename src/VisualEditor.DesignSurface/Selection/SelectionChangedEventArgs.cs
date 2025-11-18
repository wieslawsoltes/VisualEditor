namespace VisualEditor.DesignSurface.Selection;

public sealed class SelectionChangedEventArgs : EventArgs
{
    public SelectionChangedEventArgs(IReadOnlyCollection<string> selectedIds)
    {
        SelectedIds = selectedIds;
    }

    public IReadOnlyCollection<string> SelectedIds { get; }
}
