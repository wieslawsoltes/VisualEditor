namespace VisualEditor.DesignSurface.Selection;

public sealed class SelectionService
{
    private readonly HashSet<string> _selectedIds = new(StringComparer.Ordinal);

    public event EventHandler? SelectionChanged;

    public IReadOnlyCollection<string> SelectedIds => _selectedIds;

    public bool IsSelected(string id) => _selectedIds.Contains(id);

    public void SelectSingle(string id)
    {
        if (_selectedIds.Count == 1 && _selectedIds.Contains(id))
        {
            return;
        }

        _selectedIds.Clear();
        _selectedIds.Add(id);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Toggle(string id)
    {
        if (!_selectedIds.Add(id))
        {
            _selectedIds.Remove(id);
        }

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetSelection(IEnumerable<string> ids)
    {
        _selectedIds.Clear();
        foreach (var id in ids)
        {
            _selectedIds.Add(id);
        }

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        if (_selectedIds.Count == 0)
        {
            return;
        }

        _selectedIds.Clear();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
}
