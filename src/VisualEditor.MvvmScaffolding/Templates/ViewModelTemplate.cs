namespace VisualEditor.MvvmScaffolding.Templates;

public static class ViewModelTemplate
{
    public static string Create(string @namespace, string className, IEnumerable<string> properties, IEnumerable<string> commands)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"namespace {@namespace};");
        sb.AppendLine();
        sb.AppendLine("using VisualEditor.Core.MVVM;");
        sb.AppendLine();
        sb.AppendLine($"public partial class {className} : ViewModelBase");
        sb.AppendLine("{");
        foreach (var property in properties)
        {
            sb.AppendLine($"    public string {property} {{ get; set; }} = string.Empty;");
        }
        foreach (var command in commands)
        {
            sb.AppendLine($"    public RelayCommand {command}Command {{ get; }}");
        }
        sb.AppendLine("}");
        return sb.ToString();
    }
}
