using System.Collections.ObjectModel;

namespace VisualEditor.PropertyGrid.ViewModels;

public sealed class PropertyGroupViewModel
{
    public PropertyGroupViewModel(string name, IEnumerable<PropertyEntryViewModel> entries)
    {
        Name = name;
        Entries = new ObservableCollection<PropertyEntryViewModel>(entries.OrderBy(e => e.DisplayName));
    }

    public string Name { get; }

    public ObservableCollection<PropertyEntryViewModel> Entries { get; }
}
