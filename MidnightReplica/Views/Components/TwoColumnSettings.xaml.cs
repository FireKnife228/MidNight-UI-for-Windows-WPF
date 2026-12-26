using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace MidnightReplica.Views.Components;

/// <summary>Standard two-column (312 + 24 + 312) scrollable card layout.</summary>
public partial class TwoColumnSettings : UserControl
{
    public static readonly DependencyProperty LeftCardsProperty = DependencyProperty.Register(
        nameof(LeftCards), typeof(IEnumerable), typeof(TwoColumnSettings), new PropertyMetadata(null));

    public static readonly DependencyProperty RightCardsProperty = DependencyProperty.Register(
        nameof(RightCards), typeof(IEnumerable), typeof(TwoColumnSettings), new PropertyMetadata(null));

    public TwoColumnSettings()
    {
        InitializeComponent();
    }

    public IEnumerable? LeftCards
    {
        get => (IEnumerable?)GetValue(LeftCardsProperty);
        set => SetValue(LeftCardsProperty, value);
    }

    public IEnumerable? RightCards
    {
        get => (IEnumerable?)GetValue(RightCardsProperty);
        set => SetValue(RightCardsProperty, value);
    }
}
