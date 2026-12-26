using System.Windows;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views;

public partial class LoaderWindow : Window
{
    public LoaderWindow(LoaderViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Cs2Icon.Source = AssetLoader.Image("loader_cs2.png");
        Closed += (_, _) => viewModel.LoadingFinished -= OnLoadingFinished;
        viewModel.LoadingFinished += OnLoadingFinished;
    }

    /// <summary>Raised when the loader reaches the end of its startup progress.</summary>
    public event Action? LoadingFinished;

    private void OnLoadingFinished()
    {
        LoadingFinished?.Invoke();
    }

    private void OnDragWindow(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && e.OriginalSource is not System.Windows.Controls.Button)
        {
            try
            {
                DragMove();
            }
            catch (InvalidOperationException)
            {
                // DragMove can throw when the mouse button was released between the event and the call.
            }
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
