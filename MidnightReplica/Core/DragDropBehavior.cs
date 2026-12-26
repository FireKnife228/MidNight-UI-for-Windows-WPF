using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace MidnightReplica.Core;

/// <summary>Clipboard/drag-and-drop data format identifiers used by the ESP preview.</summary>
public static class PreviewDrag
{
    /// <summary>A palette chip dragged onto the preview (value: feature id).</summary>
    public const string FeatureIdFormat = "MidnightReplica.PreviewFeatureId";

    /// <summary>A settings row (checkbox) dragged onto the preview (value: row label).</summary>
    public const string SettingLabelFormat = "MidnightReplica.SettingLabel";

    /// <summary>An active preview element dragged off the preview (value: feature id).</summary>
    public const string MoveFeatureFormat = "MidnightReplica.PreviewFeatureMove";
}

/// <summary>
/// Attached behaviour: makes a settings row a drag source that carries its label, so it can be
/// dropped onto the ESP preview and mapped to a preview feature.
/// </summary>
public static class DragDropBehavior
{
    private static Point _start;
    private static FrameworkElement? _source;

    public static readonly DependencyProperty SettingLabelProperty = DependencyProperty.RegisterAttached(
        "SettingLabel", typeof(string), typeof(DragDropBehavior), new PropertyMetadata(null, OnSettingLabelChanged));

    public static void SetSettingLabel(DependencyObject element, string? value) =>
        element.SetValue(SettingLabelProperty, value);

    public static string? GetSettingLabel(DependencyObject element) =>
        (string?)element.GetValue(SettingLabelProperty);

    private static void OnSettingLabelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement element)
        {
            return;
        }

        element.PreviewMouseLeftButtonDown -= OnMouseDown;
        element.PreviewMouseLeftButtonUp -= OnMouseUp;
        element.PreviewMouseMove -= OnMouseMove;

        if (e.NewValue is string label && label.Length > 0)
        {
            element.PreviewMouseLeftButtonDown += OnMouseDown;
            element.PreviewMouseLeftButtonUp += OnMouseUp;
            element.PreviewMouseMove += OnMouseMove;
        }
    }

    private static void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement element || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        // Never intercept clicks on the checkbox, color swatch or other buttons inside the row.
        if (IsInteractive(e.OriginalSource as DependencyObject))
        {
            _source = null;
            return;
        }

        _start = e.GetPosition(null);
        _source = element;
        element.CaptureMouse();
    }

    private static void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        _source = null;
        if (sender is FrameworkElement element && element.IsMouseCaptured)
        {
            element.ReleaseMouseCapture();
        }
    }

    private static void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_source is null || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        var position = e.GetPosition(null);
        if (Math.Abs(position.X - _start.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(position.Y - _start.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        var element = _source;
        _source = null;
        if (element.IsMouseCaptured)
        {
            element.ReleaseMouseCapture();
        }

        var label = GetSettingLabel(element);
        if (string.IsNullOrEmpty(label))
        {
            return;
        }

        DragDrop.DoDragDrop(element, new DataObject(PreviewDrag.SettingLabelFormat, label), DragDropEffects.Copy);
    }

    private static bool IsInteractive(DependencyObject? source)
    {
        while (source is not null)
        {
            if (source is ButtonBase or TextBoxBase or ScrollBar or Thumb or Selector)
            {
                return true;
            }

            source = source is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(source)
                : LogicalTreeHelper.GetParent(source);
        }

        return false;
    }
}
