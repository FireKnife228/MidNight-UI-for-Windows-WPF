using System.Windows;
using System.Windows.Input;

namespace MidnightReplica.Views;

public partial class SuccessDialog : Window
{
    public SuccessDialog()
    {
        InitializeComponent();
    }

    /// <summary>True when the user confirmed the dialog with OK or Enter.</summary>
    public bool Confirmed { get; private set; }

    private void OnOkClick(object sender, RoutedEventArgs e)
    {
        Confirmed = true;
        Close();
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        Confirmed = false;
        Close();
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Confirmed = false;
            Close();
        }
        else if (e.Key == Key.Enter)
        {
            Confirmed = true;
            Close();
        }
    }

    private void OnTitleMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
}
