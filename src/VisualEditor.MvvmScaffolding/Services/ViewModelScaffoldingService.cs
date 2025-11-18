using VisualEditor.MvvmScaffolding.Templates;

namespace VisualEditor.MvvmScaffolding.Services;

public sealed class ViewModelScaffoldingService
{
    public string Generate(string @namespace, string className, IEnumerable<string> properties, IEnumerable<string> commands)
    {
        return ViewModelTemplate.Create(@namespace, className, properties, commands);
    }
}
