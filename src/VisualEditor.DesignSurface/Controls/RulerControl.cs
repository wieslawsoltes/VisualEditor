using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace VisualEditor.DesignSurface.Controls;

public class RulerControl : Control
{
    public static readonly StyledProperty<bool> IsVerticalProperty =
        AvaloniaProperty.Register<RulerControl, bool>(nameof(IsVertical));

    public static readonly StyledProperty<double> ZoomProperty =
        AvaloniaProperty.Register<RulerControl, double>(nameof(Zoom), 1.0);

    public static readonly StyledProperty<double> OffsetProperty =
        AvaloniaProperty.Register<RulerControl, double>(nameof(Offset));

    public static readonly StyledProperty<double> MajorStepProperty =
        AvaloniaProperty.Register<RulerControl, double>(nameof(MajorStep), 50.0);

    public bool IsVertical
    {
        get => GetValue(IsVerticalProperty);
        set => SetValue(IsVerticalProperty, value);
    }

    public double Zoom
    {
        get => GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }

    public double Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    public double MajorStep
    {
        get => GetValue(MajorStepProperty);
        set => SetValue(MajorStepProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var rect = new Rect(Bounds.Size);
        context.FillRectangle(new SolidColorBrush(Color.Parse("#2B2B30")), rect);

        var pen = new Pen(Brushes.Gray, 1);
        var zoom = Math.Max(Zoom, 0.05);
        var step = Math.Max(MajorStep * zoom, 8);
        var offset = Offset;
        var start = Mod(-offset, step);
        var length = IsVertical ? rect.Height : rect.Width;
        var typeface = new Typeface("Segoe UI");

        for (var pos = start; pos < length; pos += step)
        {
            if (IsVertical)
            {
                context.DrawLine(pen, new Point(rect.Left, pos), new Point(rect.Right, pos));
                var value = ((pos + offset) / zoom).ToString("0", CultureInfo.InvariantCulture);
                var formatted = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10, Brushes.LightGray);
                context.DrawText(formatted, new Point(rect.Left + 4, pos + 2));
            }
            else
            {
                context.DrawLine(pen, new Point(pos, rect.Top), new Point(pos, rect.Bottom));
                var value = ((pos + offset) / zoom).ToString("0", CultureInfo.InvariantCulture);
                var formatted = new FormattedText(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10, Brushes.LightGray);
                context.DrawText(formatted, new Point(pos + 2, rect.Top + 4));
            }
        }
    }

    private static double Mod(double value, double modulus)
    {
        var remainder = value % modulus;
        if (remainder < 0)
        {
            remainder += modulus;
        }

        return remainder;
    }
}
