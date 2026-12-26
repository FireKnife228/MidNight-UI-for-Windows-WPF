namespace MidnightReplica.Models;

/// <summary>Full snapshot of the overlay settings written to a config file in the config folder.</summary>
public sealed class ConfigSnapshot
{
    public string Name { get; set; } = string.Empty;
    public string SavedAt { get; set; } = string.Empty;
    public Dictionary<string, OptionState> Options { get; set; } = new();
    public Dictionary<string, List<string>> Previews { get; set; } = new();
    public List<string> SelectedWeapons { get; set; } = new();
    public string? WeaponCategory { get; set; }
    public OverlaySettingsState? Overlay { get; set; }
}

/// <summary>State of the header settings flyout (language, DPI scales, key binds).</summary>
public sealed class OverlaySettingsState
{
    public string Language { get; set; } = "English";
    public string EspDpiScale { get; set; } = "100%";
    public string DpiScale { get; set; } = "100%";
    public string MenuKey { get; set; } = "Insert";
    public string VisualsKey { get; set; } = "Delete";
    public string InputKey { get; set; } = "End";
}
