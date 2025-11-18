using VisualEditor.DocumentModel.Xaml;

namespace VisualEditor.XamlEditing.Sync;

public sealed class XamlDiffResult
{
    public XamlDiffResult(IReadOnlyList<string> changes)
    {
        Changes = changes;
    }

    public IReadOnlyList<string> Changes { get; }

    public bool HasChanges => Changes.Count > 0;
}

public sealed class XamlDiffService
{
    public XamlDiffResult Diff(XamlDocument oldDocument, XamlDocument newDocument)
    {
        var changes = new List<string>();
        if (!string.Equals(oldDocument.Root.Name, newDocument.Root.Name, StringComparison.Ordinal))
        {
            changes.Add($"Root changed: {oldDocument.Root.Name} -> {newDocument.Root.Name}");
        }

        CompareNodes(oldDocument.Root, newDocument.Root, changes, path: oldDocument.Root.Name);
        return new XamlDiffResult(changes);
    }

    private void CompareNodes(XamlNode oldNode, XamlNode newNode, IList<string> changes, string path)
    {
        foreach (var attribute in oldNode.Attributes)
        {
            if (!newNode.Attributes.TryGetValue(attribute.Key, out var value) || value != attribute.Value)
            {
                changes.Add($"{path} attribute '{attribute.Key}' changed");
            }
        }

        var oldCount = oldNode.Children.Count;
        var newCount = newNode.Children.Count;
        var max = Math.Max(oldCount, newCount);
        for (var i = 0; i < max; i++)
        {
            if (i >= oldCount)
            {
                changes.Add($"{path} child added: {newNode.Children[i].Name}");
                continue;
            }

            if (i >= newCount)
            {
                changes.Add($"{path} child removed: {oldNode.Children[i].Name}");
                continue;
            }

            var oldChild = oldNode.Children[i];
            var newChild = newNode.Children[i];
            if (oldChild.Name != newChild.Name)
            {
                changes.Add($"{path} child #{i} changed: {oldChild.Name} -> {newChild.Name}");
            }

            CompareNodes(oldChild, newChild, changes, path + "." + newChild.Name);
        }
    }
}
