using System.Collections.ObjectModel;
using System.Linq;
using VisualEditor.BindingDesigner.Models;
using VisualEditor.BindingDesigner.Services;
using VisualEditor.Core.MVVM;

namespace VisualEditor.BindingDesigner.ViewModels;

public sealed class BindingDesignerViewModel : ViewModelBase
{
    private readonly BindingExpressionValidator _validator;
    private readonly BindingSuggestionService _suggestions;
    private readonly Action<string> _commit;
    private BindingContextDescriptor _context;
    private string _expression = string.Empty;
    private BindingExpressionValidationResult _validation = BindingExpressionValidationResult.Success;

    public BindingDesignerViewModel(
        BindingExpressionValidator validator,
        BindingSuggestionService suggestions,
        BindingContextDescriptor context,
        Action<string>? commit = null)
    {
        _validator = validator;
        _suggestions = suggestions;
        _context = context;
        _commit = commit ?? (_ => { });
        Suggestions = new ObservableCollection<BindingSuggestion>();
        RefreshSuggestions();
    }

    public string Expression
    {
        get => _expression;
        set
        {
            if (SetProperty(ref _expression, value))
            {
                Validate();
                RefreshSuggestions();
            }
        }
    }

    public BindingExpressionValidationResult Validation
    {
        get => _validation;
        private set => SetProperty(ref _validation, value);
    }

public ObservableCollection<BindingSuggestion> Suggestions { get; }

    public void ApplySuggestion(BindingSuggestion suggestion)
    {
        Expression = suggestion.InsertText;
        Commit();
    }

    public void UpdateContext(BindingContextDescriptor context)
    {
        _context = context;
        Validate();
        RefreshSuggestions();
    }

    public void Commit()
    {
        var result = _validator.Validate(Expression, _context);
        if (result.IsValid)
        {
            _commit(Expression);
        }
    }

    private void Validate()
    {
        Validation = _validator.Validate(Expression, _context);
    }

    private void RefreshSuggestions()
    {
        Suggestions.Clear();
        foreach (var suggestion in _suggestions.GetSuggestions(Expression?.Split('.').LastOrDefault() ?? string.Empty, _context))
        {
            Suggestions.Add(suggestion);
        }
    }
}
