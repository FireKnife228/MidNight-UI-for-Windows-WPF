using System.Windows.Input;
using MidnightReplica.Core;

namespace MidnightReplica.Models;

/// <summary>State of the small flyout opened from the header gear icon.</summary>
public sealed class OverlaySettings : ObservableObject
{
    private static readonly string[][] KeyCycles =
    {
        new[] { "Insert", "Delete", "End", "Home" },
        new[] { "Delete", "End", "Home", "Insert" },
        new[] { "End", "Home", "Insert", "Delete" }
    };

    private string _language = "English";
    private string _espDpiScale = "100%";
    private string _dpiScale = "100%";
    private string _menuKey = "Insert";
    private string _visualsKey = "Delete";
    private string _inputKey = "End";

    public OverlaySettings()
    {
        CycleKeyCommand = new RelayCommand(CycleKey);
    }

    public IReadOnlyList<string> Languages { get; } = new[] { "English", "Русский" };
    public IReadOnlyList<string> Scales { get; } = new[] { "100%", "125%", "150%", "75%" };

    public string Language { get => _language; set => SetProperty(ref _language, value); }
    public string EspDpiScale { get => _espDpiScale; set => SetProperty(ref _espDpiScale, value); }
    public string DpiScale { get => _dpiScale; set => SetProperty(ref _dpiScale, value); }
    public string MenuKey { get => _menuKey; set => SetProperty(ref _menuKey, value); }
    public string VisualsKey { get => _visualsKey; set => SetProperty(ref _visualsKey, value); }
    public string InputKey { get => _inputKey; set => SetProperty(ref _inputKey, value); }

    public ICommand CycleKeyCommand { get; }

    private void CycleKey(object? parameter)
    {
        var index = parameter is string s && int.TryParse(s, out var parsed) ? parsed : 0;
        if (index < 0 || index >= KeyCycles.Length)
        {
            return;
        }

        switch (index)
        {
            case 0:
                MenuKey = Next(KeyCycles[0], MenuKey);
                break;
            case 1:
                VisualsKey = Next(KeyCycles[1], VisualsKey);
                break;
            case 2:
                InputKey = Next(KeyCycles[2], InputKey);
                break;
        }
    }

    private static string Next(string[] cycle, string current)
    {
        var i = Array.IndexOf(cycle, current);
        return cycle[(i + 1) % cycle.Length];
    }
}
