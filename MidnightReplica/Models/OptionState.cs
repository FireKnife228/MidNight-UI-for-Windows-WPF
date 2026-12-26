using System.Windows.Media;

namespace MidnightReplica.Models;

/// <summary>Serializable value of a single setting row (checkbox state, slider value, dropdown selection, ...).</summary>
public sealed class OptionState
{
    public bool? Checked { get; set; }
    public bool? Keybind { get; set; }
    public double? Value { get; set; }
    public double? UpperValue { get; set; }
    public string? Selected { get; set; }
    public string? Swatch { get; set; }

    public OptionState Clone() => (OptionState)MemberwiseClone();

    public static OptionState From(SettingItem item) => item switch
    {
        CheckOption check => new OptionState
        {
            Checked = check.IsChecked,
            Keybind = check.HasKeybind ? check.KeybindActive : null,
            Swatch = check.HasSwatch ? ToHex(check.Swatch) : null
        },
        SliderOption slider => new OptionState
        {
            Value = slider.Value,
            UpperValue = slider.IsRange ? slider.UpperValue : null,
            Keybind = slider.HasKeybind ? slider.KeybindActive : null
        },
        DropdownOption drop => new OptionState { Selected = drop.SelectedItem },
        KeyRowOption row => new OptionState { Keybind = row.KeybindActive },
        ColorLegendOption legend => new OptionState { Swatch = ToHex(legend.Swatch) },
        _ => new OptionState()
    };

    public static void ApplyTo(SettingItem item, OptionState state)
    {
        switch (item)
        {
            case CheckOption check:
                if (state.Checked is bool isChecked)
                {
                    check.IsChecked = isChecked;
                }

                if (state.Keybind is bool keybind && check.HasKeybind)
                {
                    check.KeybindActive = keybind;
                }

                if (state.Swatch is not null && check.HasSwatch && TryBrush(state.Swatch, out var checkBrush))
                {
                    check.Swatch = checkBrush;
                }

                break;

            case SliderOption slider:
                if (state.Value is double value)
                {
                    slider.Value = Math.Clamp(value, slider.Minimum, slider.Maximum);
                }

                if (state.UpperValue is double upper && slider.IsRange)
                {
                    slider.UpperValue = Math.Clamp(Math.Max(upper, slider.Value), slider.Minimum, slider.Maximum);
                }

                if (state.Keybind is bool sliderKey && slider.HasKeybind)
                {
                    slider.KeybindActive = sliderKey;
                }

                break;

            case DropdownOption drop:
                if (state.Selected is not null && drop.Items.Contains(state.Selected))
                {
                    drop.SelectedItem = state.Selected;
                }

                break;

            case KeyRowOption row:
                if (state.Keybind is bool rowKey)
                {
                    row.KeybindActive = rowKey;
                }

                break;

            case ColorLegendOption legend:
                if (state.Swatch is not null && TryBrush(state.Swatch, out var legendBrush))
                {
                    legend.Swatch = legendBrush;
                }

                break;
        }
    }

    private static string? ToHex(Brush brush) =>
        brush is SolidColorBrush solid ? $"#{solid.Color.R:X2}{solid.Color.G:X2}{solid.Color.B:X2}" : null;

    private static bool TryBrush(string hex, out Brush brush)
    {
        try
        {
            if (ColorConverter.ConvertFromString(hex) is Color color)
            {
                var solid = new SolidColorBrush(color);
                solid.Freeze();
                brush = solid;
                return true;
            }
        }
        catch (FormatException)
        {
            // Invalid colour stored in a config file: keep the current swatch.
        }

        brush = Brushes.White;
        return false;
    }
}
