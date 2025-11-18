using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Microsoft.Extensions.DependencyInjection;
using VisualEditor.AnimationTimeline.Models;
using VisualEditor.AnimationTimeline.Services;
using VisualEditor.DesignSurface.Controls;
using VisualEditor.DocumentModel.Xaml;
using VisualEditor.ResponsiveLayout.Extensions;
using VisualEditor.ResponsiveLayout.Models;
using VisualEditor.ResponsiveLayout.Services;
using VisualEditor.TemplateGallery.Models;
using VisualEditor.TemplateGallery.Services;
using VisualEditor.TestingHarness.Snapshot;

namespace VisualEditor.Desktop;

public partial class MainWindow : Window
{
    private readonly TemplateCatalogService _templateCatalog;
    private readonly DevicePreviewService _devicePreviewService;
    private readonly LayoutSuggestionService _layoutSuggestionService;
    private readonly TimelinePlaybackService _timelineService;
    private readonly SnapshotService _snapshotService;
    private readonly BreakpointManager _breakpointManager;

    private readonly DesignSurfaceControl _designSurface;
    private readonly ListBox _templateList;
    private readonly ComboBox _deviceCombo;
    private readonly ListBox _suggestionList;
    private readonly Slider _timelineSlider;
    private readonly Button _snapshotButton;

    private IDisposable? _deviceBinding;
    private string? _currentDocumentPath;

    public MainWindow() : this(
        GetService<TemplateCatalogService>(),
        GetService<DevicePreviewService>(),
        GetService<LayoutSuggestionService>(),
        GetService<TimelinePlaybackService>(),
        GetService<SnapshotService>(),
        GetService<BreakpointManager>())
    {
    }

    public MainWindow(
        TemplateCatalogService templateCatalog,
        DevicePreviewService devicePreviewService,
        LayoutSuggestionService layoutSuggestionService,
        TimelinePlaybackService timelineService,
        SnapshotService snapshotService,
        BreakpointManager breakpointManager)
    {
        InitializeComponent();
#if DEBUG
        this.AttachDevTools();
#endif
        _templateCatalog = templateCatalog;
        _devicePreviewService = devicePreviewService;
        _layoutSuggestionService = layoutSuggestionService;
        _timelineService = timelineService;
        _snapshotService = snapshotService;
        _breakpointManager = breakpointManager;

        _designSurface = this.FindControl<DesignSurfaceControl>("DesignSurface")!;
        _templateList = this.FindControl<ListBox>("TemplateList")!;
        _deviceCombo = this.FindControl<ComboBox>("DeviceCombo")!;
        _suggestionList = this.FindControl<ListBox>("SuggestionList")!;
        _timelineSlider = this.FindControl<Slider>("TimelineSlider")!;
        _snapshotButton = this.FindControl<Button>("SnapshotButton")!;

        InitializeUi();
    }

    private void InitializeUi()
    {
        _templateList.ItemsSource = _templateCatalog.Templates;
        _templateList.SelectionChanged += async (_, __) => await LoadSelectedTemplateAsync().ConfigureAwait(false);

        var devices = _breakpointManager.Profiles.SelectMany(p => p.Devices).ToList();
        _deviceCombo.ItemsSource = devices;
        _deviceCombo.SelectionChanged += (_, __) =>
        {
            if (_deviceCombo.SelectedItem is DeviceProfile profile)
            {
                _devicePreviewService.SetDevice(profile);
            }
        };
        _deviceCombo.SelectedIndex = devices.Count > 0 ? 0 : -1;

        _timelineSlider.ValueChanged += (_, args) =>
        {
            _timelineService.Seek(_designSurface, args.NewValue);
        };

        _snapshotButton.Click += async (_, __) => await CaptureSnapshotAsync().ConfigureAwait(false);

        _deviceBinding = _designSurface.BindDevicePreview(_devicePreviewService);
    }

    private async Task LoadSelectedTemplateAsync()
    {
        if (_templateList.SelectedItem is not TemplateDescriptor descriptor)
        {
            return;
        }

        var tempPath = Path.Combine(Path.GetTempPath(), $"{descriptor.Id}_{Guid.NewGuid():N}.axaml");
        Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);

        var document = await _templateCatalog.InstantiateAsync(descriptor.Id, tempPath).ConfigureAwait(false);
        _currentDocumentPath = tempPath;

        _designSurface.Content = new TextBlock
        {
            Text = $"Preview: {descriptor.Name}",
            FontSize = 32,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        PopulateDesignNodes(document);
        RefreshSuggestions();
        SetupTimeline();
    }

    private void PopulateDesignNodes(XamlDocument document)
    {
        _designSurface.Nodes.Clear();
        double currentY = 0;
        AddNode(document.Root, null, 0, ref currentY);
    }

    private void AddNode(XamlNode node, string? parentId, int depth, ref double currentY)
    {
        var id = ResolveId(node);
        var designNode = new DesignNode
        {
            Id = id,
            ParentId = parentId,
            TypeName = node.Name,
            Bounds = new Avalonia.Rect(30 + depth * 30, currentY, 240, 60)
        };

        _designSurface.Nodes.Add(designNode);
        currentY += 70;

        foreach (var child in node.Children)
        {
            AddNode(child, id, depth + 1, ref currentY);
        }
    }

    private static string ResolveId(XamlNode node)
    {
        if (node.Attributes.TryGetValue("x:Name", out var name) && !string.IsNullOrWhiteSpace(name))
        {
            return name!;
        }

        return $"{node.Name}_{Guid.NewGuid():N}";
    }

    private void RefreshSuggestions()
    {
        var suggestions = _designSurface.GetLayoutSuggestions(_layoutSuggestionService);
        _suggestionList.ItemsSource = suggestions;
    }

    private void SetupTimeline()
    {
        if (_designSurface.Nodes.Count == 0)
        {
            return;
        }

        var node = _designSurface.Nodes.First();
        var track = new TimelineTrack(node.Id, "Opacity");
        track.AddKeyframe(new TimelineKeyframe(0, "Opacity", 0.0));
        track.AddKeyframe(new TimelineKeyframe(5, "Opacity", 1.0));

        var state = new TimelineState("Default", new[] { track });
        _timelineService.SetState(_designSurface, state);
        _timelineSlider.Minimum = 0;
        _timelineSlider.Maximum = 5;
    }

    private async Task CaptureSnapshotAsync()
    {
        if (_currentDocumentPath is null)
        {
            return;
        }

        var snapshotPath = Path.Combine(Path.GetTempPath(), $"visualeditor_snapshot_{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.json");
        await using var stream = File.Create(snapshotPath);
        await _snapshotService.CaptureAsync(_currentDocumentPath, _designSurface, stream).ConfigureAwait(false);
    }

    protected override void OnClosed(EventArgs e)
    {
        _deviceBinding?.Dispose();
        base.OnClosed(e);
    }

    private static T GetService<T>() where T : notnull
    {
        if (App.Services is null)
        {
            throw new InvalidOperationException("Service provider not initialized yet.");
        }

        return App.Services.GetRequiredService<T>();
    }
}
