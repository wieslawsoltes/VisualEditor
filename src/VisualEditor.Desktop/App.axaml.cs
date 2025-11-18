using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using VisualEditor.AnimationTimeline.DependencyInjection;
using VisualEditor.BindingDesigner.DependencyInjection;
using VisualEditor.Collaboration.DependencyInjection;
using VisualEditor.Core.DependencyInjection;
using VisualEditor.DocumentModel.Documents;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.PropertyGrid.DependencyInjection;
using VisualEditor.ResponsiveLayout.DependencyInjection;
using VisualEditor.ResourceManager.DependencyInjection;
using VisualEditor.TemplateGallery.DependencyInjection;
using VisualEditor.TestingHarness.DependencyInjection;
using VisualEditor.XamlEditing.DependencyInjection;

namespace VisualEditor.Desktop;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = default!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Services = ConfigureServices();
            desktop.MainWindow = Services.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddVisualEditorCore();
        services.AddXamlEditingServices();
        services.AddPropertyGrid();
        services.AddBindingDesigner();
        services.AddResponsiveLayout();
        services.AddTemplateGallery();
        services.AddAnimationTimeline();
        services.AddTestingHarness();
        services.AddResourceManager();
        services.AddCollaborationServices();

        services.AddSingleton<IXamlDocumentSerializer, XamlDocumentSerializer>();
        services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();

        services.AddTransient<MainWindow>();

        return services.BuildServiceProvider();
    }
}
