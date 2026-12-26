using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views.Components;

/// <summary>ESP preview card: draggable feature chips, drop target and removable preview elements.</summary>
public partial class PreviewCard : UserControl
{
    public static readonly DependencyProperty PreviewProperty = DependencyProperty.Register(
        nameof(Preview), typeof(PreviewViewModel), typeof(PreviewCard), new PropertyMetadata(null));

    private Point _chipStart;
    private PreviewFeature? _chipFeature;

    public PreviewCard()
    {
        InitializeComponent();
    }

    public PreviewViewModel? Preview
    {
        get => (PreviewViewModel?)GetValue(PreviewProperty);
        set => SetValue(PreviewProperty, value);
    }

    // ------------------------------------------------------------------ Palette drag source

    private void OnChipMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && sender is FrameworkElement { DataContext: PreviewFeature feature } element)
        {
            _chipStart = e.GetPosition(this);
            _chipFeature = feature;
            element.CaptureMouse();
        }
    }

    private void OnChipMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var feature = _chipFeature;
        _chipFeature = null;
        if (sender is FrameworkElement element && element.IsMouseCaptured)
        {
            element.ReleaseMouseCapture();
        }

        // A click without dragging toggles the feature on the preview.
        if (feature is not null)
        {
            Preview?.Toggle(feature.Id);
        }
    }

    private void OnChipMouseMove(object sender, MouseEventArgs e)
    {
        if (_chipFeature is null || e.LeftButton != MouseButtonState.Pressed || sender is not FrameworkElement source)
        {
            return;
        }

        var position = e.GetPosition(this);
        if (Math.Abs(position.X - _chipStart.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(position.Y - _chipStart.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        var feature = _chipFeature;
        _chipFeature = null;
        if (source.IsMouseCaptured)
        {
            source.ReleaseMouseCapture();
        }

        DragDrop.DoDragDrop(source, new DataObject(PreviewDrag.FeatureIdFormat, feature.Id), DragDropEffects.Copy);
    }

    // ------------------------------------------------------------------ Preview drop target

    private void OnSurfaceDragOver(object sender, DragEventArgs e)
    {
        if (TryResolveDrop(e.Data, out _, out var effects))
        {
            e.Effects = effects;
            Surface.ShowDropHint = effects == DragDropEffects.Copy;
        }
        else
        {
            e.Effects = DragDropEffects.None;
            Surface.ShowDropHint = false;
        }

        e.Handled = true;
    }

    private void OnSurfaceDragLeave(object sender, DragEventArgs e)
    {
        Surface.ShowDropHint = false;
    }

    private void OnSurfaceDrop(object sender, DragEventArgs e)
    {
        Surface.ShowDropHint = false;
        if (TryResolveDrop(e.Data, out var activate, out var effects))
        {
            activate?.Invoke();
            e.Effects = effects;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    private bool TryResolveDrop(IDataObject data, out Action? activate, out DragDropEffects effects)
    {
        activate = null;
        effects = DragDropEffects.None;
        var preview = Preview;
        if (preview is null)
        {
            return false;
        }

        if (data.GetDataPresent(PreviewDrag.FeatureIdFormat) &&
            data.GetData(PreviewDrag.FeatureIdFormat) is string featureId &&
            preview.Find(featureId) is not null)
        {
            activate = () => preview.Activate(featureId);
            effects = DragDropEffects.Copy;
            return true;
        }

        if (data.GetDataPresent(PreviewDrag.SettingLabelFormat) &&
            data.GetData(PreviewDrag.SettingLabelFormat) is string label &&
            preview.CanActivateByLabel(label))
        {
            activate = () => preview.ActivateByLabel(label);
            effects = DragDropEffects.Copy;
            return true;
        }

        if (data.GetDataPresent(PreviewDrag.MoveFeatureFormat))
        {
            // Dragging an existing preview element back onto the preview keeps it.
            effects = DragDropEffects.Move;
            return true;
        }

        return false;
    }
}
