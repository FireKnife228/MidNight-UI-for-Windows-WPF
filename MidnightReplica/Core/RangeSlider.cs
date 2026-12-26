using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace MidnightReplica.Core;

/// <summary>
/// Native-drawn slider that supports both single-value and dual-thumb range modes.
/// </summary>
public sealed class RangeSlider : FrameworkElement
{
    private const double Inset = 5.0;
    private const double ThumbRadius = 5.0;
    private const double HitRadius = 14.0;
    private const double TrackThickness = 2.0;

    private enum DragTarget { None, Lower, Upper }

    private DragTarget _drag = DragTarget.None;

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(RangeSlider),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(RangeSlider),
        new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(RangeSlider),
        new FrameworkPropertyMetadata(0.0,
            FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty UpperValueProperty = DependencyProperty.Register(
        nameof(UpperValue), typeof(double), typeof(RangeSlider),
        new FrameworkPropertyMetadata(1.0,
            FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty IsRangeProperty = DependencyProperty.Register(
        nameof(IsRange), typeof(bool), typeof(RangeSlider),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step), typeof(double), typeof(RangeSlider),
        new FrameworkPropertyMetadata(0.001, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty AccentProperty = DependencyProperty.Register(
        nameof(Accent), typeof(Brush), typeof(RangeSlider),
        new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty TrackProperty = DependencyProperty.Register(
        nameof(Track), typeof(Brush), typeof(RangeSlider),
        new FrameworkPropertyMetadata(Brushes.DimGray, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ThumbFillProperty = DependencyProperty.Register(
        nameof(ThumbFill), typeof(Brush), typeof(RangeSlider),
        new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double UpperValue { get => (double)GetValue(UpperValueProperty); set => SetValue(UpperValueProperty, value); }
    public bool IsRange { get => (bool)GetValue(IsRangeProperty); set => SetValue(IsRangeProperty, value); }
    public double Step { get => (double)GetValue(StepProperty); set => SetValue(StepProperty, value); }
    public Brush Accent { get => (Brush)GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
    public Brush Track { get => (Brush)GetValue(TrackProperty); set => SetValue(TrackProperty, value); }
    public Brush ThumbFill { get => (Brush)GetValue(ThumbFillProperty); set => SetValue(ThumbFillProperty, value); }

    public RangeSlider()
    {
        SnapsToDevicePixels = true;
        Cursor = Cursors.Hand;
        Focusable = false;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 160.0 : availableSize.Width;
        return new Size(width, 18.0);
    }

    protected override void OnRender(DrawingContext dc)
    {
        var w = ActualWidth;
        var h = ActualHeight;
        if (w <= Inset * 2 || h <= 0)
        {
            return;
        }

        var y = h / 2.0;
        var left = Inset;
        var right = w - Inset;
        var span = right - left;

        var trackPen = new Pen(Track, TrackThickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        dc.DrawLine(trackPen, new Point(left, y), new Point(right, y));

        var low = Math.Clamp(Math.Min(Value, IsRange ? UpperValue : Value), Minimum, Maximum);
        var high = Math.Clamp(IsRange ? UpperValue : Value, Minimum, Maximum);
        var lowX = left + (low - Minimum) / RangeSpan * span;
        var highX = left + (high - Minimum) / RangeSpan * span;

        if (IsRange)
        {
            if (highX > lowX)
            {
                dc.DrawLine(new Pen(Accent, TrackThickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round
                }, new Point(lowX, y), new Point(highX, y));
            }

            DrawThumb(dc, lowX, y);
            DrawThumb(dc, highX, y);
        }
        else
        {
            if (highX > left)
            {
                dc.DrawLine(new Pen(Accent, TrackThickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round
                }, new Point(left, y), new Point(highX, y));
            }

            DrawThumb(dc, highX, y);
        }
    }

    private double RangeSpan => Math.Max(Maximum - Minimum, 1e-9);

    private void DrawThumb(DrawingContext dc, double x, double y)
    {
        dc.DrawEllipse(ThumbFill, new Pen(Accent, 2.0), new Point(x, y), ThumbRadius, ThumbRadius);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        var point = e.GetPosition(this);
        var w = ActualWidth;
        var left = Inset;
        var span = Math.Max(w - Inset * 2, 1.0);
        var x = Math.Clamp(point.X, left, w - Inset);

        if (!IsRange)
        {
            _drag = DragTarget.Lower;
            UpdateValue(x, left, span, DragTarget.Lower);
        }
        else
        {
            var lowX = PositionOf(Math.Min(Value, UpperValue), left, span);
            var highX = PositionOf(Math.Max(Value, UpperValue), left, span);
            var distLow = Math.Abs(x - lowX);
            var distHigh = Math.Abs(x - highX);

            if (Math.Min(distLow, distHigh) <= HitRadius)
            {
                _drag = distLow <= distHigh ? DragTarget.Lower : DragTarget.Upper;
            }
            else if (x < lowX)
            {
                _drag = DragTarget.Lower;
            }
            else if (x > highX)
            {
                _drag = DragTarget.Upper;
            }
            else
            {
                _drag = (x - lowX) <= (highX - x) ? DragTarget.Lower : DragTarget.Upper;
            }

            UpdateValue(x, left, span, _drag);
        }

        CaptureMouse();
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_drag == DragTarget.None || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        var w = ActualWidth;
        var left = Inset;
        var span = Math.Max(w - Inset * 2, 1.0);
        var x = Math.Clamp(e.GetPosition(this).X, left, w - Inset);
        UpdateValue(x, left, span, _drag);
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (_drag != DragTarget.None)
        {
            _drag = DragTarget.None;
            ReleaseMouseCapture();
            e.Handled = true;
        }
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        _drag = DragTarget.None;
    }

    private double PositionOf(double value, double left, double span)
        => left + (Math.Clamp(value, Minimum, Maximum) - Minimum) / RangeSpan * span;

    private void UpdateValue(double x, double left, double span, DragTarget target)
    {
        var raw = Minimum + (x - left) / span * RangeSpan;
        var stepped = Step > 0 ? Math.Round((raw - Minimum) / Step) * Step + Minimum : raw;
        stepped = Math.Clamp(stepped, Minimum, Maximum);

        if (!IsRange)
        {
            SetCurrentValue(ValueProperty, stepped);
            return;
        }

        if (target == DragTarget.Lower)
        {
            var upper = Math.Max(UpperValue, Value);
            SetCurrentValue(ValueProperty, Math.Min(stepped, upper));
            if (Value > UpperValue)
            {
                SetCurrentValue(UpperValueProperty, Value);
            }
        }
        else
        {
            var lower = Math.Min(Value, UpperValue);
            SetCurrentValue(UpperValueProperty, Math.Max(stepped, lower));
            if (UpperValue < Value)
            {
                SetCurrentValue(ValueProperty, UpperValue);
            }
        }
    }
}
