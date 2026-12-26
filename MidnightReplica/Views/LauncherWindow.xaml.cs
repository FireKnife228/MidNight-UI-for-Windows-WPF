using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views;

public partial class LauncherWindow : Window
{
    public LauncherWindow(LauncherViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += OnLoaded;
        Closed += (_, _) => viewModel.Completed -= OnCompleted;
        viewModel.Completed += OnCompleted;
    }

    /// <summary>Raised when the launcher finishes its connection sequence.</summary>
    public event Action? Finished;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        StartSpin(BaseSpinnerRotate, 1.1);
        StartSpin(LoginSpinnerRotate, 1.0);
    }

    private void StartSpin(RotateTransform transform, double seconds)
    {
        var animation = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(seconds))
        {
            RepeatBehavior = RepeatBehavior.Forever
        };
        transform.BeginAnimation(RotateTransform.AngleProperty, animation);
    }

    private void OnCompleted()
    {
        Finished?.Invoke();
    }

    private void OnDragWindow(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
