using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace MidnightReplica.Views.Components;

/// <summary>Renders a vertical list of settings cards using the shared CardTemplate.</summary>
public partial class SettingsColumn : UserControl
{
    public static readonly DependencyProperty CardsProperty = DependencyProperty.Register(
        nameof(Cards), typeof(IEnumerable), typeof(SettingsColumn), new PropertyMetadata(null));

    public SettingsColumn()
    {
        InitializeComponent();
    }

    public IEnumerable? Cards
    {
        get => (IEnumerable?)GetValue(CardsProperty);
        set => SetValue(CardsProperty, value);
    }
}
