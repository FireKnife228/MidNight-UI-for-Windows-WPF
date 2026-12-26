using System.Windows;
using MidnightReplica.ViewModels;

namespace MidnightReplica.Views;

public partial class OverlayWindow : Window
{
    public OverlayWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.UnloadRequested += OnUnloadRequested;
        Closed += (_, _) => viewModel.UnloadRequested -= OnUnloadRequested;
    }

    /// <summary>Raised when the user presses UNLOAD inside the overlay.</summary>
    public event Action? UnloadRequested;

    private void OnUnloadRequested()
    {
        UnloadRequested?.Invoke();
    }
}
