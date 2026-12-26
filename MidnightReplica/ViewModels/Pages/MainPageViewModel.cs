using System.Collections.ObjectModel;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class MainPageViewModel : PageViewModelBase
{
    public MainPageViewModel()
    {
        UnloadCommand = new RelayCommand(() => UnloadRequested?.Invoke());

        LeftCards = new ObservableCollection<CardViewModel>
        {
            new("Main",
                Check("Trusted mode"),
                Check("Auto-accept"),
                Check("Streaming mode"),
                Check("Third-person", hasKeybind: true),
                Check("Unlock spectator"),
                Check("Zeus bot", hasKeybind: true),
                Check("Knife bot", hasKeybind: true),
                Drop("Hit sound", "Off", new[] { "Off", "Apex", "CS:GO", "Rust", "Bells" }, hasGear: true),
                Drop("Kill sound", "Off", new[] { "Off", "Apex", "CS:GO", "Rust", "Bells" }, hasGear: true),
                Drop("Clan Tag", "None", "None", "Midnight", "Custom"))
        };

        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Panic keys",
                KeyRow("Menu key"),
                KeyRow("Visuals key"),
                KeyRow("Input key")),
            new("Unload",
                new ActionOption("UNLOAD"))
        };
    }

    public ObservableCollection<CardViewModel> LeftCards { get; }
    public ObservableCollection<CardViewModel> RightCards { get; }
    public System.Windows.Input.ICommand UnloadCommand { get; }

    public event Action? UnloadRequested;
}
