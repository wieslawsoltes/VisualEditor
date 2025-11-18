namespace VisualEditor.BindingDesigner.Models;

public sealed class BindingContextDescriptor
{
    public BindingContextDescriptor(Type viewModelType, IReadOnlyDictionary<string, Type> properties)
    {
        ViewModelType = viewModelType;
        Properties = properties;
    }

    public Type ViewModelType { get; }

    public IReadOnlyDictionary<string, Type> Properties { get; }
}
