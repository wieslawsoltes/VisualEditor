using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using VisualEditor.ComponentCatalog;
using VisualEditor.Core.Configuration;
using VisualEditor.DesignSurface.DragDrop;
using VisualEditor.DesignSurface.Grids;
using VisualEditor.DesignSurface.Overlays;
using VisualEditor.DesignSurface.Selection;
using VisualEditor.DesignSurface.Tree;
using SelectionChangedEventArgs = VisualEditor.DesignSurface.Selection.SelectionChangedEventArgs;

namespace VisualEditor.DesignSurface.Controls;

public class DesignSurfaceControl : ContentControl
{
    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, double>(
            nameof(Zoom),
            1.0,
            coerce: (_, value) => Math.Clamp(value, 0.05, 8.0));

    public static readonly StyledProperty<Vector> OffsetProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, Vector>(nameof(Offset), Vector.Zero);

    public static readonly StyledProperty<bool> ShowGridProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, bool>(nameof(ShowGrid), true);

    public static readonly StyledProperty<bool> SnapToGridProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, bool>(nameof(SnapToGrid), true);

    public static readonly StyledProperty<double> GridSizeProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, double>(
            nameof(GridSize),
            8.0,
            coerce: (_, value) => Math.Max(2.0, value));

    public static readonly StyledProperty<bool> ShowRulersProperty =
        AvaloniaProperty.Register<DesignSurfaceControl, bool>(nameof(ShowRulers), true);

    private readonly SelectionService _selectionService = new();
    private readonly ObservableCollection<IDesignOverlay> _overlays = new();
    private readonly ObservableCollection<DesignNode> _nodes = new();
    private readonly IToolboxCatalog _defaultCatalog = BuiltInToolboxCatalog.CreateDefault();
    private readonly List<IDesignSurfaceDropHandler> _dropHandlers = new();
    private IDesignSurfaceDropHandler? _activeDropHandler;
    private DeviceFrameOverlay? _deviceFrameOverlay;
    private IDesignTreeMirror? _treeMirror;
    private ContentPresenter? _presenter;
    private bool _isPanning;
    private bool _isDraggingSelection;
    private Point _panOrigin;
    private Vector _offsetOrigin;
    private Point _selectionDragOrigin;
    private Vector _lastDragDelta;
    private Vector _totalSelectionDelta;
    private Matrix _contentMatrix = Matrix.Identity;
    private Rect? _dropPreview;

    public DesignSurfaceControl()
    {
        ClipToBounds = true;
        Focusable = true;
        SnapGrid = new SnapGridService();
        Overlays.CollectionChanged += (_, _) => InvalidateVisual();
        _selectionService.SelectionChanged += OnSelectionServiceChanged;

        RegisterDropHandler(new ToolboxDropHandler(_defaultCatalog));

        Avalonia.Input.DragDrop.SetAllowDrop(this, true);
        AddHandler(Avalonia.Input.DragDrop.DragEnterEvent, OnDragEnter, RoutingStrategies.Tunnel);
        AddHandler(Avalonia.Input.DragDrop.DragOverEvent, OnDragOver, RoutingStrategies.Tunnel);
        AddHandler(Avalonia.Input.DragDrop.DragLeaveEvent, OnDragLeave, RoutingStrategies.Tunnel);
        AddHandler(Avalonia.Input.DragDrop.DropEvent, OnDrop, RoutingStrategies.Tunnel);
    }

    public event EventHandler<SelectionChangedEventArgs>? SelectionChanged;
    public event EventHandler<SelectionTransformEventArgs>? SelectionTransformDelta;
    public event EventHandler<ToolboxDropEventArgs>? ToolboxItemDropped;

    public IFeatureFlagService? FeatureFlagService { get; set; }

    public ObservableCollection<IDesignOverlay> Overlays => _overlays;
    public ObservableCollection<DesignNode> Nodes => _nodes;
    public SelectionService Selection => _selectionService;
    public ISnapGridService SnapGrid { get; }

    public IDesignTreeMirror? TreeMirror
    {
        get => _treeMirror;
        set
        {
            if (_treeMirror == value)
            {
                return;
            }

            if (_treeMirror is not null)
            {
                _treeMirror.TreeChanged -= OnTreeMirrorChanged;
            }

            _treeMirror = value;
            if (_treeMirror is not null)
            {
                _treeMirror.TreeChanged += OnTreeMirrorChanged;
                SyncNodesWithMirror();
            }
            else
            {
                Nodes.Clear();
            }
        }
    }

    public IReadOnlyList<IDesignSurfaceDropHandler> DropHandlers => _dropHandlers;

    public void RegisterDropHandler(IDesignSurfaceDropHandler handler, bool prepend = true)
    {
        if (handler is null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        if (prepend)
        {
            _dropHandlers.Insert(0, handler);
        }
        else
        {
            _dropHandlers.Add(handler);
        }
    }

    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public Vector Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    public bool ShowGrid
    {
        get => GetValue(ShowGridProperty);
        set => SetValue(ShowGridProperty, value);
    }

    public bool SnapToGrid
    {
        get => GetValue(SnapToGridProperty);
        set => SetValue(SnapToGridProperty, value);
    }

    public double GridSize
    {
        get => GetValue(GridSizeProperty);
        set => SetValue(GridSizeProperty, value);
    }

    public bool ShowRulers
    {
        get => GetValue(ShowRulersProperty);
        set => SetValue(ShowRulersProperty, value);
    }

    public ViewportState Viewport => new()
    {
        Zoom = Zoom,
        Offset = Offset,
        SnapToGrid = SnapToGrid,
        GridSize = GridSize
    };

    public void SetDeviceFrame(Size deviceSize, double scale)
    {
        if (_deviceFrameOverlay is null)
        {
            _deviceFrameOverlay = new DeviceFrameOverlay(deviceSize, scale);
            Overlays.Insert(0, _deviceFrameOverlay);
        }
        else
        {
            _deviceFrameOverlay.Update(deviceSize, scale);
        }

        InvalidateVisual();
    }

    public void ClearDeviceFrame()
    {
        if (_deviceFrameOverlay is null)
        {
            return;
        }

        Overlays.Remove(_deviceFrameOverlay);
        _deviceFrameOverlay = null;
        InvalidateVisual();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _presenter = e.NameScope.Find<ContentPresenter>("PART_ContentPresenter");
        UpdateTransform();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsMiddleButtonPressed || point.Properties.IsRightButtonPressed)
        {
            _isPanning = true;
            _panOrigin = point.Position;
            _offsetOrigin = Offset;
            e.Pointer.Capture(this);
            e.Handled = true;
            return;
        }

        if (point.Properties.IsLeftButtonPressed)
        {
            Focus();
            var contentPoint = ToContentPoint(point.Position);
            var node = HitTestNode(contentPoint);
            var multiSelect = e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            if (node is not null)
            {
                if (multiSelect)
                {
                    Selection.Toggle(node.Id);
                }
                else
                {
                    Selection.SelectSingle(node.Id);
                }

                _isDraggingSelection = true;
                _selectionDragOrigin = point.Position;
                _lastDragDelta = Vector.Zero;
                _totalSelectionDelta = Vector.Zero;
                e.Pointer.Capture(this);
                e.Handled = true;
            }
            else if (!multiSelect)
            {
                Selection.Clear();
            }
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_isPanning)
        {
            e.Pointer.Capture(null);
            _isPanning = false;
            e.Handled = true;
        }

        if (_isDraggingSelection)
        {
            e.Pointer.Capture(null);
            _isDraggingSelection = false;
            if (_totalSelectionDelta != Vector.Zero && Selection.SelectedIds.Count > 0)
            {
                RaiseSelectionTransform(Vector.Zero, true, _totalSelectionDelta);
            }
            _lastDragDelta = Vector.Zero;
            _totalSelectionDelta = Vector.Zero;
            e.Handled = true;
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_isPanning)
        {
            var position = e.GetPosition(this);
            var delta = position - _panOrigin;
            Offset = _offsetOrigin + delta;
            e.Handled = true;
            return;
        }

        if (_isDraggingSelection)
        {
            var current = ToContentPoint(e.GetPosition(this));
            var origin = ToContentPoint(_selectionDragOrigin);
            var delta = current - origin;
            var snapped = SnapVector(delta);
            var incremental = snapped - _lastDragDelta;
            if (incremental != Vector.Zero)
            {
                _lastDragDelta = snapped;
                _totalSelectionDelta += incremental;
                RaiseSelectionTransform(incremental, false, _totalSelectionDelta);
            }
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            return;
        }

        var delta = e.Delta.Y > 0 ? 1.1 : 0.9;
        Zoom *= delta;
        e.Handled = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Selection.SelectedIds.Any())
        {
            return;
        }

        var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 10 : 1;
        Vector delta = e.Key switch
        {
            Key.Left => new Vector(-step, 0),
            Key.Right => new Vector(step, 0),
            Key.Up => new Vector(0, -step),
            Key.Down => new Vector(0, step),
            _ => Vector.Zero
        };

        if (delta == Vector.Zero)
        {
            return;
        }

        delta = SnapVector(delta);
        RaiseSelectionTransform(delta, true, delta);
        e.Handled = true;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (ShowGrid)
        {
            DrawGrid(context);
        }

        if (ShowRulers)
        {
            DrawRulers(context);
        }

        if (_dropPreview.HasValue)
        {
            DrawDropPreview(context, _dropPreview.Value);
        }

        DrawSelection(context);

        if (Overlays.Count > 0)
        {
            var renderContext = new OverlayRenderContext(_contentMatrix, new Rect(Bounds.Size), Zoom);
            foreach (var overlay in Overlays)
            {
                overlay.Render(context, renderContext);
            }
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _ = RefreshFlagsAsync();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ZoomProperty || change.Property == OffsetProperty)
        {
            UpdateTransform();
        }
        else if (change.Property == GridSizeProperty)
        {
            SnapGrid.GridSize = GridSize;
            InvalidateVisual();
        }
        else if (change.Property == SnapToGridProperty)
        {
            SnapGrid.IsEnabled = SnapToGrid;
        }
    }

    public Point ToContentPoint(Point viewPoint)
    {
        if (!_contentMatrix.TryInvert(out var inverse))
        {
            return viewPoint;
        }

        return inverse.Transform(viewPoint);
    }

    public (DesignNode? Node, int Index) CalculateInsertion(Point contentPoint)
    {
        if (Nodes.Count == 0)
        {
            return (null, 0);
        }

        var ordered = Nodes.OrderBy(n => n.Bounds.Top).ToList();
        for (var i = 0; i < ordered.Count; i++)
        {
            var node = ordered[i];
            var midpoint = node.Bounds.Top + node.Bounds.Height / 2;
            if (contentPoint.Y < midpoint)
            {
                return (node, i);
            }
        }

        return (ordered.Last(), ordered.Count);
    }

    public void RaiseToolboxDrop(ToolboxDropEventArgs args)
        => ToolboxItemDropped?.Invoke(this, args);

    private void OnDragEnter(object? sender, DragEventArgs e)
    {
        _activeDropHandler = ResolveDropHandler(e);
        if (_activeDropHandler is null)
        {
            return;
        }

        var preview = _activeDropHandler.CreatePreview(this, e);
        SetDropPreview(preview.Bounds);
        e.Handled = true;
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        var handler = _activeDropHandler ?? ResolveDropHandler(e);
        if (handler is null)
        {
            return;
        }

        _activeDropHandler = handler;
        var preview = handler.CreatePreview(this, e);
        SetDropPreview(preview.Bounds);
        e.Handled = true;
    }

    private void OnDragLeave(object? sender, DragEventArgs e)
    {
        ClearDropPreview();
        _activeDropHandler = null;
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {
        var handler = _activeDropHandler ?? ResolveDropHandler(e);
        if (handler is null)
        {
            return;
        }

        await handler.HandleDropAsync(this, e);
        ClearDropPreview();
        _activeDropHandler = null;
        e.Handled = true;
    }

    private void OnSelectionServiceChanged(object? sender, EventArgs e)
    {
        foreach (var node in Nodes)
        {
            node.IsSelected = Selection.IsSelected(node.Id);
        }

        SelectionChanged?.Invoke(this, new SelectionChangedEventArgs(Selection.SelectedIds.ToArray()));
        InvalidateVisual();
    }

    private async Task RefreshFlagsAsync()
    {
        if (FeatureFlagService is null)
        {
            return;
        }

        await FeatureFlagService.RefreshAsync();
        ShowGrid = FeatureFlagService.IsEnabled("editor.designsurface.grid");
        ShowRulers = FeatureFlagService.IsEnabled("editor.designsurface.rulers");
        SnapToGrid = FeatureFlagService.IsEnabled("editor.designsurface.snap");
    }

    private void UpdateTransform()
    {
        var matrix = Matrix.CreateTranslation(Offset.X, Offset.Y) * Matrix.CreateScale(Zoom, Zoom);
        _contentMatrix = matrix;
        if (_presenter is not null)
        {
            _presenter.RenderTransform = new MatrixTransform(matrix);
        }

        InvalidateVisual();
    }

    private void DrawGrid(DrawingContext context)
    {
        var spacing = Math.Max(4, GridSize * Zoom);
        var pen = new Pen(new SolidColorBrush(Color.Parse("#1FFFFFFF")), 1);
        var width = Bounds.Width;
        var height = Bounds.Height;
        var startX = Mod(-Offset.X, spacing);
        for (var x = startX; x < width; x += spacing)
        {
            context.DrawLine(pen, new Point(x, 0), new Point(x, height));
        }

        var startY = Mod(-Offset.Y, spacing);
        for (var y = startY; y < height; y += spacing)
        {
            context.DrawLine(pen, new Point(0, y), new Point(width, y));
        }
    }

    private void DrawRulers(DrawingContext context)
    {
        var thickness = 24;
        var background = new SolidColorBrush(Color.Parse("#282828"));
        var textBrush = Brushes.LightGray;
        var pen = new Pen(Brushes.Gray, 1);
        var horizontalRect = new Rect(0, 0, Bounds.Width, thickness);
        var verticalRect = new Rect(0, 0, thickness, Bounds.Height);
        context.FillRectangle(background, horizontalRect);
        context.FillRectangle(background, verticalRect);
        DrawRulerTicks(context, horizontalRect, true, pen, textBrush);
        DrawRulerTicks(context, verticalRect, false, pen, textBrush);
    }

    private void DrawRulerTicks(DrawingContext context, Rect rect, bool horizontal, Pen pen, IBrush textBrush)
    {
        var zoom = Zoom;
        var spacing = Math.Max(10, GridSize * zoom);
        var offset = horizontal ? Offset.X : Offset.Y;
        var length = horizontal ? rect.Width : rect.Height;
        var start = Mod(-offset, spacing);
        var typeface = new Typeface("Segoe UI");

        for (var pos = start; pos < length; pos += spacing)
        {
            if (horizontal)
            {
                context.DrawLine(pen, new Point(pos, rect.Top), new Point(pos, rect.Bottom));
                var value = ((pos + offset) / zoom).ToString("0", CultureInfo.InvariantCulture);
                var formatted = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10, textBrush);
                context.DrawText(formatted, new Point(pos + 2, rect.Top + 4));
            }
            else
            {
                context.DrawLine(pen, new Point(rect.Left, pos), new Point(rect.Right, pos));
                var value = ((pos + offset) / zoom).ToString("0", CultureInfo.InvariantCulture);
                var formatted = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10, textBrush);
                context.DrawText(formatted, new Point(rect.Left + 4, pos + 2));
            }
        }
    }

    private void DrawSelection(DrawingContext context)
    {
        var pen = new Pen(Brushes.DeepSkyBlue, 1 / Zoom, dashStyle: DashStyle.Dash);
        foreach (var node in Nodes.Where(n => n.IsSelected))
        {
            var rect = ToViewRect(node.Bounds);
            context.DrawRectangle(null, pen, rect);
        }
    }

    private void DrawDropPreview(DrawingContext context, Rect contentRect)
    {
        var rect = ToViewRect(contentRect);
        var brush = new SolidColorBrush(Color.FromArgb(50, 33, 150, 243));
        var pen = new Pen(Brushes.DodgerBlue, 1 / Zoom, dashStyle: DashStyle.Dot);
        context.FillRectangle(brush, rect);
        context.DrawRectangle(null, pen, rect);
    }

    private Rect ToViewRect(Rect contentRect)
    {
        var topLeft = _contentMatrix.Transform(contentRect.TopLeft);
        var bottomRight = _contentMatrix.Transform(contentRect.BottomRight);
        return new Rect(topLeft, bottomRight);
    }

    private DesignNode? HitTestNode(Point contentPoint)
    {
        var treeNode = _treeMirror?.HitTest(contentPoint);
        if (treeNode is not null)
        {
            return Nodes.FirstOrDefault(n => n.Id == treeNode.Id);
        }

        return Nodes.LastOrDefault(node => node.Bounds.Contains(contentPoint));
    }

    private void SetDropPreview(Rect? rect)
    {
        _dropPreview = rect;
        InvalidateVisual();
    }

    private void ClearDropPreview()
    {
        if (_dropPreview.HasValue)
        {
            _dropPreview = null;
            InvalidateVisual();
        }
    }

    private void RaiseSelectionTransform(Vector delta, bool isFinal, Vector totalDelta)
    {
        var args = new SelectionTransformEventArgs(Selection.SelectedIds.ToArray(), delta, isFinal, totalDelta);
        SelectionTransformDelta?.Invoke(this, args);
    }

    private void OnTreeMirrorChanged(object? sender, EventArgs e) => SyncNodesWithMirror();

    private void SyncNodesWithMirror()
    {
        if (_treeMirror is null)
        {
            Nodes.Clear();
            return;
        }

        var selected = new HashSet<string>(Selection.SelectedIds, StringComparer.Ordinal);
        Nodes.Clear();
        foreach (var treeNode in _treeMirror.Nodes)
        {
            Nodes.Add(new DesignNode
            {
                Id = treeNode.Id,
                ParentId = treeNode.ParentId,
                Bounds = treeNode.Bounds,
                TypeName = treeNode.TypeName,
                IsSelected = selected.Contains(treeNode.Id)
            });
        }

        InvalidateVisual();
    }

    private double Mod(double value, double modulus)
    {
        var remainder = value % modulus;
        if (remainder < 0)
        {
            remainder += modulus;
        }

        return remainder;
    }

    private Vector SnapVector(Vector delta)
    {
        if (!SnapGrid.IsEnabled)
        {
            return delta;
        }

        var snapped = SnapGrid.Snap(new Point(delta.X, delta.Y));
        return new Vector(snapped.X, snapped.Y);
    }

    private IDesignSurfaceDropHandler? ResolveDropHandler(DragEventArgs e)
    {
        foreach (var handler in _dropHandlers)
        {
            if (handler.CanHandle(e))
            {
                return handler;
            }
        }

        return null;
    }
}
