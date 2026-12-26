using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MidnightReplica.Views.Components;

/// <summary>Compact dark dropdown used for settings fields, sort selectors and tag filters.</summary>
public partial class DropdownField : UserControl
{
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource), typeof(IEnumerable), typeof(DropdownField), new PropertyMetadata(null));

    public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register(
        nameof(SelectedItem), typeof(object), typeof(DropdownField),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen), typeof(bool), typeof(DropdownField), new PropertyMetadata(false));

    public static readonly DependencyProperty ShowCaretProperty = DependencyProperty.Register(
        nameof(ShowCaret), typeof(bool), typeof(DropdownField), new PropertyMetadata(false));

    public static readonly DependencyProperty FieldBackgroundProperty = DependencyProperty.Register(
        nameof(FieldBackground), typeof(Brush), typeof(DropdownField),
        new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x1A, 0x1D, 0x21))));

    public static readonly DependencyProperty FieldBorderBrushProperty = DependencyProperty.Register(
        nameof(FieldBorderBrush), typeof(Brush), typeof(DropdownField),
        new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty FieldBorderThicknessProperty = DependencyProperty.Register(
        nameof(FieldBorderThickness), typeof(Thickness), typeof(DropdownField), new PropertyMetadata(new Thickness(0)));

    public static readonly DependencyProperty FieldPaddingProperty = DependencyProperty.Register(
        nameof(FieldPadding), typeof(Thickness), typeof(DropdownField), new PropertyMetadata(new Thickness(14, 0, 8, 0)));

    public DropdownField()
    {
        InitializeComponent();
    }

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public bool ShowCaret
    {
        get => (bool)GetValue(ShowCaretProperty);
        set => SetValue(ShowCaretProperty, value);
    }

    public Brush FieldBackground
    {
        get => (Brush)GetValue(FieldBackgroundProperty);
        set => SetValue(FieldBackgroundProperty, value);
    }

    public Brush FieldBorderBrush
    {
        get => (Brush)GetValue(FieldBorderBrushProperty);
        set => SetValue(FieldBorderBrushProperty, value);
    }

    public Thickness FieldBorderThickness
    {
        get => (Thickness)GetValue(FieldBorderThicknessProperty);
        set => SetValue(FieldBorderThicknessProperty, value);
    }

    public Thickness FieldPadding
    {
        get => (Thickness)GetValue(FieldPaddingProperty);
        set => SetValue(FieldPaddingProperty, value);
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsOpen && List.SelectedItem is not null)
        {
            IsOpen = false;
        }
    }
}
