namespace VisualEditor.ComponentCatalog;

public static class BuiltInToolboxCatalog
{
    public static IToolboxCatalog CreateDefault()
    {
        return ToolboxCatalog.Create(builder =>
        {
            builder.AddSection("Layout", layout =>
            {
                layout.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.grid",
                    displayName: "Grid",
                    category: "Layout",
                    iconGlyph: "󱁐",
                    defaultXaml: "<Grid><Grid.RowDefinitions><RowDefinition Height=\"*\"/><RowDefinition Height=\"*\"/></Grid.RowDefinitions><Grid.ColumnDefinitions><ColumnDefinition Width=\"*\"/><ColumnDefinition Width=\"*\"/></Grid.ColumnDefinitions></Grid>",
                    supportedContainers: new[] { "Panel", "ContentControl" }));

                layout.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.stackpanel",
                    displayName: "StackPanel",
                    category: "Layout",
                    iconGlyph: "󰍧",
                    defaultXaml: "<StackPanel Orientation=\"Vertical\" Spacing=\"8\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));

                layout.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.canvas",
                    displayName: "Canvas",
                    category: "Layout",
                    iconGlyph: "󰝉",
                    defaultXaml: "<Canvas Width=\"200\" Height=\"200\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));
            });

            builder.AddSection("Input", input =>
            {
                input.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.button",
                    displayName: "Button",
                    category: "Input",
                    iconGlyph: "󰍴",
                    defaultXaml: "<Button Content=\"Button\" Width=\"120\" Height=\"32\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));

                input.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.textbox",
                    displayName: "TextBox",
                    category: "Input",
                    iconGlyph: "󰟐",
                    defaultXaml: "<TextBox Width=\"200\" Text=\"Sample text\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));
            });

            builder.AddSection("Content", content =>
            {
                content.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.textblock",
                    displayName: "TextBlock",
                    category: "Content",
                    iconGlyph: "󰧭",
                    defaultXaml: "<TextBlock Text=\"Hello Avalonia\" FontSize=\"18\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));

                content.AddItem(new ToolboxItemDescriptor(
                    id: "avalonia.image",
                    displayName: "Image",
                    category: "Content",
                    iconGlyph: "󰋩",
                    defaultXaml: "<Image Width=\"200\" Height=\"120\" Stretch=\"UniformToFill\" />",
                    supportedContainers: new[] { "Panel", "ContentControl" }));
            });
        });
    }
}
