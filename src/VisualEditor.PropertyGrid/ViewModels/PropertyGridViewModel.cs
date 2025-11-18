using System.Collections.ObjectModel;
using System.Linq;
using VisualEditor.Core.MVVM;
using VisualEditor.PropertyGrid.Models;
using VisualEditor.PropertyGrid.Services;

namespace VisualEditor.PropertyGrid.ViewModels;

public sealed class PropertyGridViewModel : ViewModelBase
{
    private readonly PropertyGridService _service;
    private PropertySelectionContext? _selection;

    public PropertyGridViewModel(PropertyGridService service)
    {
        _service = service;
        Groups = new ObservableCollection<PropertyGroupViewModel>();
    }

    public ObservableCollection<PropertyGroupViewModel> Groups { get; }

    public PropertySelectionContext? Selection
    {
        get => _selection;
        private set => SetProperty(ref _selection, value);
    }

    public void UpdateSelection(PropertySelectionContext? selection)
    {
        Selection = selection;
        Groups.Clear();
        if (selection is null)
        {
            return;
        }

        var groups = _service.Build(selection);
        foreach (var group in groups)
        {
            Groups.Add(group);
        }
    }

    public void RefreshValues()
    {
        foreach (var entry in Groups.SelectMany(g => g.Entries))
        {
            entry.RefreshValue();
        }
    }
}
