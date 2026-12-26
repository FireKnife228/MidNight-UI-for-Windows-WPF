using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MidnightReplica.Views.Components;

/// <summary>Horizontal page tabs shown in the overlay header band.</summary>
public partial class TabStrip : UserControl
{
    public static readonly DependencyProperty TabsProperty = DependencyProperty.Register(
        nameof(Tabs), typeof(IEnumerable), typeof(TabStrip), new PropertyMetadata(null));

    public static readonly DependencyProperty SelectTabCommandProperty = DependencyProperty.Register(
        nameof(SelectTabCommand), typeof(ICommand), typeof(TabStrip), new PropertyMetadata(null));

    public TabStrip()
    {
        InitializeComponent();
    }

    public IEnumerable? Tabs
    {
        get => (IEnumerable?)GetValue(TabsProperty);
        set => SetValue(TabsProperty, value);
    }

    public ICommand? SelectTabCommand
    {
        get => (ICommand?)GetValue(SelectTabCommandProperty);
        set => SetValue(SelectTabCommandProperty, value);
    }
}
