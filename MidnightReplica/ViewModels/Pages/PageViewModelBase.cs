using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

/// <summary>
/// Shared behaviour for every overlay page: tab strip, option factories, swatch and keybind commands.
/// Options created through the factories are registered in a persistent state map keyed by
/// "scope/label#occurrence", so values survive tab rebuilds and can be exported/imported for configs.
/// </summary>
public abstract class PageViewModelBase : ObservableObject
{
    private static readonly Color[] SwatchPalette =
    {
        Colors.White, Color.FromRgb(0x4A, 0xA6, 0xDA), Color.FromRgb(0xFF, 0x2E, 0x3A),
        Color.FromRgb(0x32, 0xE0, 0x7A), Color.FromRgb(0xF2, 0xEA, 0x00), Color.FromRgb(0x9B, 0x5C, 0xFF),
        Color.FromRgb(0xFF, 0x8A, 0x2A), Color.FromRgb(0x8A, 0x8F, 0x94), Color.FromRgb(0x00, 0x00, 0x00)
    };

    private readonly Dictionary<string, OptionState> _optionState = new();
    private readonly Dictionary<string, SettingItem> _liveOptions = new();
    private readonly Dictionary<string, int> _labelCounters = new();
    private string _buildScope = "default";
    private PageTab? _selectedTab;

    protected PageViewModelBase()
    {
        CycleColorCommand = new RelayCommand(CycleColor);
        ToggleKeybindCommand = new RelayCommand(ToggleKeybind);
        SelectTabCommand = new RelayCommand(SelectTab);
    }

    public ObservableCollection<PageTab> Tabs { get; } = new();
    public ICommand SelectTabCommand { get; }

    /// <summary>ESP previews owned by the page (persisted in config snapshots).</summary>
    public virtual IEnumerable<PreviewViewModel> Previews => Array.Empty<PreviewViewModel>();

    /// <summary>Prefix used for persisted option keys; unique per page view-model type.</summary>
    public string SettingsKey => GetType().Name;

    public PageTab? SelectedTab
    {
        get => _selectedTab;
        set
        {
            if (ReferenceEquals(_selectedTab, value))
            {
                return;
            }

            if (_selectedTab is not null)
            {
                _selectedTab.IsSelected = false;
            }

            _selectedTab = value;

            if (_selectedTab is not null)
            {
                _selectedTab.IsSelected = true;
            }

            OnPropertyChanged();

            // Every tab state rebuilds its cards with a fresh occurrence counter, so keys stay stable.
            _buildScope = _selectedTab?.Title ?? "default";
            _labelCounters.Clear();
            OnTabChanged();
        }
    }

    public ICommand CycleColorCommand { get; }
    public ICommand ToggleKeybindCommand { get; }

    /// <summary>Sets the key scope for cards built outside of a tab switch (constructor-time card sets).</summary>
    protected void SetBuildScope(string scope)
    {
        _buildScope = scope;
        _labelCounters.Clear();
    }

    /// <summary>Returns a copy of all option values of this page, prefixed with <see cref="SettingsKey"/>.</summary>
    public Dictionary<string, OptionState> ExportState()
    {
        var result = new Dictionary<string, OptionState>();
        foreach (var pair in _optionState)
        {
            result[$"{SettingsKey}|{pair.Key}"] = pair.Value.Clone();
        }

        return result;
    }

    /// <summary>Stores loaded values for all keys of this page and applies them to the currently built options.</summary>
    public void ImportState(IReadOnlyDictionary<string, OptionState> all)
    {
        var prefix = SettingsKey + "|";
        foreach (var pair in all)
        {
            if (!pair.Key.StartsWith(prefix, StringComparison.Ordinal))
            {
                continue;
            }

            var key = pair.Key[prefix.Length..];
            _optionState[key] = pair.Value;
            if (_liveOptions.TryGetValue(key, out var option))
            {
                OptionState.ApplyTo(option, pair.Value);
            }
        }
    }

    protected void AddTabs(params string[] titles)
    {
        foreach (var title in titles)
        {
            Tabs.Add(new PageTab(title));
        }

        if (Tabs.Count > 0)
        {
            SelectedTab = Tabs[0];
        }
    }

    public virtual void SelectTab(int index)
    {
        if (index >= 0 && index < Tabs.Count)
        {
            SelectedTab = Tabs[index];
        }
    }

    protected virtual void OnTabChanged()
    {
    }

    protected static Color Hex(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    protected CheckOption Check(
        string label,
        bool isChecked = false,
        bool hasSwatch = false,
        string? swatchHex = null,
        bool hasGear = false,
        bool hasKeybind = false)
    {
        var color = swatchHex is null ? Colors.White : Hex(swatchHex);
        return Track(new CheckOption(label, isChecked, hasSwatch, color, hasGear, hasKeybind));
    }

    protected SliderOption Single(
        string label,
        double value,
        double minimum,
        double maximum,
        string format = "0.00",
        double step = 0.01,
        bool hasGear = false,
        bool hasKeybind = false)
        => Track(new SliderOption(label, value, minimum, maximum, format, step, false, null, hasGear, hasKeybind));

    protected SliderOption Range(
        string label,
        double value,
        double upperValue,
        double minimum,
        double maximum,
        string format = "0.000",
        double step = 0.001,
        bool hasKeybind = false)
        => Track(new SliderOption(label, value, minimum, maximum, format, step, true, upperValue, false, hasKeybind));

    protected DropdownOption Drop(
        string label,
        string selected,
        IEnumerable<string> items,
        bool hasGear = false,
        bool hasKeybind = false,
        bool hasInfo = false)
        => Track(new DropdownOption(label, items, selected, hasGear, hasKeybind, hasInfo));

    protected DropdownOption Drop(
        string label,
        string selected,
        string first,
        params string[] rest)
        => Track(new DropdownOption(label, new[] { first }.Concat(rest), selected));

    protected ColorLegendOption Legend(string label, string hex) => Track(new ColorLegendOption(label, Hex(hex)));

    protected KeyRowOption KeyRow(string label) => Track(new KeyRowOption(label));

    private T Track<T>(T option)
        where T : SettingItem
    {
        var occurrence = _labelCounters.TryGetValue(option.Label, out var count) ? count : 0;
        _labelCounters[option.Label] = occurrence + 1;
        var key = $"{_buildScope}/{option.Label}#{occurrence}";

        if (_optionState.TryGetValue(key, out var saved))
        {
            OptionState.ApplyTo(option, saved);
        }

        _optionState[key] = OptionState.From(option);
        _liveOptions[key] = option;

        var trackingKey = key;
        option.PropertyChanged += (_, _) =>
        {
            if (_liveOptions.TryGetValue(trackingKey, out var live) && ReferenceEquals(live, option))
            {
                _optionState[trackingKey] = OptionState.From(option);
            }
        };

        return option;
    }

    private void SelectTab(object? parameter)
    {
        if (parameter is PageTab tab)
        {
            SelectedTab = tab;
        }
    }

    private void CycleColor(object? parameter)
    {
        Brush? current = parameter switch
        {
            CheckOption check => check.Swatch,
            ColorLegendOption legend => legend.Swatch,
            _ => null
        };

        if (current is not SolidColorBrush solid)
        {
            return;
        }

        var index = Array.FindIndex(SwatchPalette, c => c == solid.Color);
        var next = new SolidColorBrush(SwatchPalette[(index + 1) % SwatchPalette.Length]);
        next.Freeze();

        switch (parameter)
        {
            case CheckOption check:
                check.Swatch = next;
                break;
            case ColorLegendOption legend:
                legend.Swatch = next;
                break;
        }
    }

    private static void ToggleKeybind(object? parameter)
    {
        switch (parameter)
        {
            case CheckOption check:
                check.KeybindActive = !check.KeybindActive;
                break;
            case KeyRowOption row:
                row.KeybindActive = !row.KeybindActive;
                break;
            case SliderOption slider:
                slider.KeybindActive = !slider.KeybindActive;
                break;
        }
    }
}
