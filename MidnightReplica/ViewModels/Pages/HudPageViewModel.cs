using System.Collections.ObjectModel;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class HudPageViewModel : PageViewModelBase
{
    public HudPageViewModel()
    {
        LeftCards = new ObservableCollection<CardViewModel>
        {
            new("Main",
                Check("Aim target hitbox", hasSwatch: true),
                Check("Aim recoil dot", hasSwatch: true, swatchHex: "#FF1A1A"),
                Check("Aim FOV"),
                Check("Penetration crosshair", hasGear: true),
                Check("Sniper crosshair", hasSwatch: true, hasGear: true),
                Check("Bind list"),
                Check("Spectator list"),
                Check("C4 Bomb info"),
                Check("Panorama extension"),
                Check("Scoreboard", hasGear: true),
                Check("Reveal vote"),
                Check("Hit marker", hasSwatch: true),
                Drop("Hit marker", "World, Screen", "World, Screen", "World", "Screen"),
                Drop("Removals", "1st person legs, Occlusion", "1st person legs, Occlusion", "1st person legs", "Occlusion"))
        };

        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Radar",
                Check("Enable", hasKeybind: true),
                Check("In-game"),
                Check("Show bomb"),
                Single("Scale", 1.00, 0.5, 2, "0.00", 0.01),
                Single("Alpha", 0.75, 0, 1.4, "0.00", 0.01),
                Legend("Teammates", "#0A84FF"),
                Legend("Enemy invisible", "#FF1A1A"),
                Legend("Enemy visible", "#F2EA00"),
                Legend("Bomb carry", "#FF00FF")),
            new("Movement",
                Check("Velocity", hasGear: true),
                Check("Indicators", hasGear: true),
                Check("Keystrokes", hasGear: true))
        };
    }

    public ObservableCollection<CardViewModel> LeftCards { get; }
    public ObservableCollection<CardViewModel> RightCards { get; }
}
