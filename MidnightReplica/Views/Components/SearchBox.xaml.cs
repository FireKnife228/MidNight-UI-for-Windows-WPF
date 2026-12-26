using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MidnightReplica.Views.Components;

/// <summary>Dark rounded search field with an overlaid placeholder.</summary>
public partial class SearchBox : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(SearchBox),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(SearchBox), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty FieldBackgroundProperty = DependencyProperty.Register(
        nameof(FieldBackground), typeof(Brush), typeof(SearchBox),
        new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x16, 0x18, 0x1C))));

    public static readonly DependencyProperty FieldBorderBrushProperty = DependencyProperty.Register(
        nameof(FieldBorderBrush), typeof(Brush), typeof(SearchBox), new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty FieldBorderThicknessProperty = DependencyProperty.Register(
        nameof(FieldBorderThickness), typeof(Thickness), typeof(SearchBox), new PropertyMetadata(new Thickness(0)));

    public static readonly DependencyProperty FieldPaddingProperty = DependencyProperty.Register(
        nameof(FieldPadding), typeof(Thickness), typeof(SearchBox), new PropertyMetadata(new Thickness(12, 0, 10, 0)));

    public static readonly DependencyProperty TextFontSizeProperty = DependencyProperty.Register(
        nameof(TextFontSize), typeof(double), typeof(SearchBox), new PropertyMetadata(12.5));

    public SearchBox()
    {
        InitializeComponent();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public void FocusInput()
    {
        Input.Focus();
        Input.CaretIndex = Input.Text.Length;
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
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

    public double TextFontSize
    {
        get => (double)GetValue(TextFontSizeProperty);
        set => SetValue(TextFontSizeProperty, value);
    }
}
