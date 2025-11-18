namespace VisualEditor.MvvmScaffolding.Services;

public sealed class CommandScaffoldingService
{
    public string CreateCommandMethod(string name, string body = "// TODO: Implement")
    {
        return $"private void {name}()\n{{\n    {body}\n}}";
    }
}
