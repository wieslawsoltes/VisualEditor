using System.Xml.Linq;

namespace VisualEditor.XamlEditing.Operations;

public sealed record XamlEditOperation(string Description, Func<XElement, Task> ApplyAsync)
{
    public static XamlEditOperation FromAction(string description, Action<XElement> action)
        => new(description, element => Task.Run(() => action(element)));
}
