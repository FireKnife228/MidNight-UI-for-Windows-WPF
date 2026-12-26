using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views;

public partial class OverlayView : UserControl
{
    public OverlayView()
    {
        InitializeComponent();
        SearchField.IsVisibleChanged += OnSearchFieldVisibilityChanged;
    }

    /// <summary>Drags the overlay window by the empty header or sidebar surface.</summary>
    private void OnWindowDragStart(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.ButtonState != MouseButtonState.Pressed)
        {
            return;
        }

        if (e.OriginalSource is DependencyObject source && HasInteractiveAncestor(source))
        {
            return;
        }

        var window = Window.GetWindow(this);
        if (window is null)
        {
            return;
        }

        try
        {
            window.DragMove();
            e.Handled = true;
        }
        catch (InvalidOperationException)
        {
            // The button was released before the modal drag loop started.
        }
    }

    private bool HasInteractiveAncestor(DependencyObject source)
    {
        for (var current = source; current is not null && !ReferenceEquals(current, this); current = VisualTreeHelper.GetParent(current))
        {
            if (current is ButtonBase or TextBoxBase or ScrollBar or Thumb or Selector)
            {
                return true;
            }
        }

        return false;
    }

    private void OnSearchFieldVisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (SearchField.IsVisible)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() => SearchField.FocusInput()));
        }
    }

    private void OnConfigDialogVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is FrameworkElement { IsVisible: true, DataContext: MainViewModel vm })
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (vm.ConfigDialog.IsInput)
                {
                    ConfigDialogInput.Focus();
                    ConfigDialogInput.SelectAll();
                }
                else
                {
                    ConfigDialogConfirm.Focus();
                }
            }));
        }
    }

    private void OnConfigDialogKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is not MainViewModel vm)
        {
            return;
        }

        if (e.Key == Key.Enter)
        {
            vm.ConfigDialog.ConfirmCommand.Execute(null);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            vm.ConfigDialog.CancelCommand.Execute(null);
            e.Handled = true;
        }
    }
}
