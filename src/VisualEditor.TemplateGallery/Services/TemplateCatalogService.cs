using System.Text.Json;
using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.TemplateGallery.Models;

namespace VisualEditor.TemplateGallery.Services;

public sealed class TemplateCatalogService
{
    private readonly List<TemplateDescriptor> _templates = new();
    private readonly IDocumentStore _documentStore;
    private readonly IXamlDocumentSerializer _serializer;

    public TemplateCatalogService(IDocumentStore documentStore, IXamlDocumentSerializer serializer)
    {
        _documentStore = documentStore;
        _serializer = serializer;

        SeedDefaults();
    }

    public IReadOnlyList<TemplateDescriptor> Templates => _templates;

    public TemplateDescriptor? GetTemplate(string id)
        => _templates.FirstOrDefault(t => t.Id == id);

    public async Task<XamlDocument> InstantiateAsync(string templateId, string targetPath, CancellationToken cancellationToken = default)
    {
        var template = GetTemplate(templateId) ?? throw new InvalidOperationException($"Template '{templateId}' not found.");
        var templateFile = Path.Combine(AppContext.BaseDirectory, "Templates", template.EntryFile);
        var xaml = await File.ReadAllTextAsync(templateFile, cancellationToken).ConfigureAwait(false);
        var document = _serializer.Deserialize(xaml, targetPath);
        await _documentStore.SaveAsync(document, cancellationToken).ConfigureAwait(false);
        return document;
    }

    private void SeedDefaults()
    {
        _templates.Add(new TemplateDescriptor(
            Id: "dashboard.basic",
            Name: "Dashboard",
            Category: "Business",
            PreviewImage: "templates/dashboard.png",
            Description: "Responsive dashboard with header, sidebar, and cards",
            EntryFile: "Dashboard.axaml",
            Metadata: new Dictionary<string, string>
            {
                ["tags"] = "dashboard,analytics",
                ["breakpoints"] = "Mobile,Tablet,Desktop"
            }));

        _templates.Add(new TemplateDescriptor(
            Id: "ecommerce.product",
            Name: "Product Page",
            Category: "E-Commerce",
            PreviewImage: "templates/product.png",
            Description: "Product showcase with gallery and call-to-action",
            EntryFile: "ProductPage.axaml",
            Metadata: new Dictionary<string, string>
            {
                ["tags"] = "commerce,detail",
                ["breakpoints"] = "Mobile,Desktop"
            }));
    }
}
