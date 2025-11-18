using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Language;

public interface IXamlLanguageService
{
    SyntaxNodeInfo Parse(string xaml);

    string Format(string xaml);

    SemanticInfo GetSemanticInfo(XamlDocument document);
}

public sealed record SemanticInfo(IReadOnlyList<SyntaxNodeInfo> Nodes, IReadOnlyDictionary<string, string> Namespaces);
