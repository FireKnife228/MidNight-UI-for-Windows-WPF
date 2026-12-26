using System.Globalization;

namespace MidnightReplica.Models;

public sealed class SliderOption : SettingItem
{
    private double _value;
    private double _upperValue;

    public SliderOption(
        string label,
        double value,
        double minimum,
        double maximum,
        string format = "0.00",
        double step = 0.01,
        bool isRange = false,
        double? upperValue = null,
        bool hasGear = false,
        bool hasKeybind = false)
        : base(label)
    {
        Minimum = minimum;
        Maximum = maximum;
        Format = format;
        Step = step;
        IsRange = isRange;
        HasGear = hasGear;
        HasKeybind = hasKeybind;
        _value = Math.Clamp(value, minimum, maximum);
        _upperValue = Math.Clamp(upperValue ?? maximum, minimum, maximum);
        if (isRange && _upperValue < _value)
        {
            _upperValue = _value;
        }
    }

    public double Minimum { get; }
    public double Maximum { get; }
    public string Format { get; }
    public double Step { get; }
    public bool IsRange { get; }
    public bool HasGear { get; }
    public bool HasKeybind { get; }
    public bool KeybindActive { get; set; }

    public override bool SupportsKeybind => HasKeybind;

    protected override void ToggleKeybind()
    {
        KeybindActive = !KeybindActive;
    }

    public double Value
    {
        get => _value;
        set
        {
            if (SetProperty(ref _value, value))
            {
                OnPropertyChanged(nameof(ValueText));
            }
        }
    }

    public double UpperValue
    {
        get => _upperValue;
        set
        {
            if (SetProperty(ref _upperValue, value))
            {
                OnPropertyChanged(nameof(ValueText));
            }
        }
    }

    // Invariant culture keeps decimal points ("0.200 - 0.250", "1000.0") like the references on any OS locale.
    public string ValueText => IsRange
        ? $"{Value.ToString(Format, CultureInfo.InvariantCulture)} - {UpperValue.ToString(Format, CultureInfo.InvariantCulture)}"
        : Value.ToString(Format, CultureInfo.InvariantCulture);
}
