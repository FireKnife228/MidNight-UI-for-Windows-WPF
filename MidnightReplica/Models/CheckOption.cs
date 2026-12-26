using System.Windows.Media;

namespace MidnightReplica.Models;

public sealed class CheckOption : SettingItem
{
    private static readonly Color[] Palette =
    {
        Colors.White, Color.FromRgb(0x4A, 0xA6, 0xDA), Color.FromRgb(0xFF, 0x2E, 0x3A),
        Color.FromRgb(0x32, 0xE0, 0x7A), Color.FromRgb(0xF2, 0xEA, 0x00), Color.FromRgb(0x9B, 0x5C, 0xFF),
        Color.FromRgb(0xFF, 0x8A, 0x2A), Color.FromRgb(0x8A, 0x8F, 0x94), Color.FromRgb(0x00, 0x00, 0x00)
    };

    private bool _isChecked;
    private bool _keybindActive;
    private Brush _swatch;

    public CheckOption(
        string label,
        bool isChecked = false,
        bool hasSwatch = false,
        Color? swatch = null,
        bool hasGear = false,
        bool hasKeybind = false)
        : base(label)
    {
        _isChecked = isChecked;
        HasSwatch = hasSwatch;
        _swatch = new SolidColorBrush(swatch ?? Colors.White);
        _swatch.Freeze();
        HasGear = hasGear;
        HasKeybind = hasKeybind;
    }

    public bool IsChecked
    {
        get => _isChecked;
        set => SetProperty(ref _isChecked, value);
    }

    public bool HasSwatch { get; }
    public bool HasGear { get; }
    public bool HasKeybind { get; }

    public override bool SupportsColor => HasSwatch;
    public override bool SupportsKeybind => HasKeybind;

    public Brush Swatch
    {
        get => _swatch;
        set => SetProperty(ref _swatch, value);
    }

    public bool KeybindActive
    {
        get => _keybindActive;
        set => SetProperty(ref _keybindActive, value);
    }

    protected override void CycleColor()
    {
        if (_swatch is not SolidColorBrush solid)
        {
            return;
        }

        var index = Array.FindIndex(Palette, c => c == solid.Color);
        var next = new SolidColorBrush(Palette[(index + 1) % Palette.Length]);
        next.Freeze();
        Swatch = next;
    }

    protected override void ToggleKeybind()
    {
        KeybindActive = !KeybindActive;
    }
}
