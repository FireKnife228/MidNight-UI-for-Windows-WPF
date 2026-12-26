using System.Windows.Media;

namespace MidnightReplica.Models;

/// <summary>Checkbox-like key binding row (used by Panic keys, grenade capture, etc.).</summary>
public sealed class KeyRowOption : SettingItem
{
    private bool _keybindActive;

    public KeyRowOption(string label, bool keybindActive = false)
        : base(label)
    {
        _keybindActive = keybindActive;
    }

    public override bool SupportsKeybind => true;

    public bool KeybindActive
    {
        get => _keybindActive;
        set => SetProperty(ref _keybindActive, value);
    }

    protected override void ToggleKeybind()
    {
        KeybindActive = !KeybindActive;
    }
}

/// <summary>Colour legend row used by the radar card.</summary>
public sealed class ColorLegendOption : SettingItem
{
    private static readonly Color[] Palette =
    {
        Color.FromRgb(0x0A, 0x84, 0xFF), Color.FromRgb(0xFF, 0x1A, 0x00), Color.FromRgb(0xF2, 0xEA, 0x00),
        Color.FromRgb(0xFF, 0x00, 0xFF), Color.FromRgb(0x00, 0xE0, 0x00), Color.FromRgb(0x00, 0xF0, 0xFF)
    };

    private Brush _swatch;

    public ColorLegendOption(string label, Color swatch)
        : base(label)
    {
        _swatch = new SolidColorBrush(swatch);
        _swatch.Freeze();
    }

    public override bool SupportsColor => true;

    public Brush Swatch
    {
        get => _swatch;
        set => SetProperty(ref _swatch, value);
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
}

/// <summary>Full-width action row (for example the UNLOAD button).</summary>
public sealed class ActionOption : SettingItem
{
    public ActionOption(string label)
        : base(label)
    {
    }
}
