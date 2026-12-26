using System.Collections.ObjectModel;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class MovementPageViewModel : PageViewModelBase
{
    public MovementPageViewModel()
    {
        LeftCards = new ObservableCollection<CardViewModel>
        {
            new("Main",
                Check("Bunny Hop"),
                Drop("Auto-strafe", "Off", new[] { "Off", "Legit", "Rage", "Directional" }, hasGear: true, hasKeybind: true),
                Check("Quick stop"))
        };

        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Additional",
                Check("Edge Jump", hasKeybind: true),
                Check("Long Jump", hasKeybind: true, hasGear: true),
                Check("Null's"),
                Check("Edge Bug", hasKeybind: true, hasGear: true),
                Check("Pixel Surf", hasKeybind: true),
                Check("Jump Bug", hasKeybind: true),
                Drop("Disable movement keys", "Edge Jump, Long Jump", "Edge Jump, Long Jump", "Edge Jump", "Long Jump", "None"))
        };
    }

    public ObservableCollection<CardViewModel> LeftCards { get; }
    public ObservableCollection<CardViewModel> RightCards { get; }
}
