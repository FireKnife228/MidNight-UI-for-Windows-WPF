using System.Collections.ObjectModel;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class ViewSettingsPageViewModel : PageViewModelBase
{
    private ObservableCollection<CardViewModel> _leftCards;
    private ObservableCollection<CardViewModel> _rightCards;

    public ViewSettingsPageViewModel()
    {
        SetBuildScope("VIEW & CAMERA");
        CameraLeft = BuildCameraLeft();
        CameraRight = BuildCameraRight();
        SetBuildScope("WORLD");
        WorldLeft = BuildWorldLeft();
        WorldRight = BuildWorldRight();
        _leftCards = CameraLeft;
        _rightCards = CameraRight;
        AddTabs("VIEW & CAMERA", "WORLD");
    }

    public ObservableCollection<CardViewModel> CameraLeft { get; }
    public ObservableCollection<CardViewModel> CameraRight { get; }
    public ObservableCollection<CardViewModel> WorldLeft { get; }
    public ObservableCollection<CardViewModel> WorldRight { get; }

    public ObservableCollection<CardViewModel> LeftCards
    {
        get => _leftCards;
        private set => SetProperty(ref _leftCards, value);
    }

    public ObservableCollection<CardViewModel> RightCards
    {
        get => _rightCards;
        private set => SetProperty(ref _rightCards, value);
    }

    protected override void OnTabChanged()
    {
        if (Tabs.Count < 2)
        {
            return;
        }

        var world = ReferenceEquals(SelectedTab, Tabs[1]);
        LeftCards = world ? WorldLeft : CameraLeft;
        RightCards = world ? WorldRight : CameraRight;
    }

    private ObservableCollection<CardViewModel> BuildCameraLeft() => new()
    {
        new CardViewModel("Gloves chams",
            Check("Gloves", hasSwatch: true, swatchHex: "#000000"),
            Drop("Type", "Solid", new[] { "Solid", "Glow", "Flat" }, hasGear: true)),
        new CardViewModel("Viewmodel chams",
            Check("Viewmodel", hasSwatch: true, swatchHex: "#8A1FFF"),
            Drop("Type", "Solid", new[] { "Solid", "Glow", "Flat" }, hasGear: true)),
        new CardViewModel("Hands chams",
            Check("Hands", hasSwatch: true, swatchHex: "#0AA5FF"),
            Drop("Type", "Solid", new[] { "Solid", "Glow", "Flat" }, hasGear: true))
    };

    private ObservableCollection<CardViewModel> BuildCameraRight() => new()
    {
        new CardViewModel("Viewmodel",
            Check("Viewmodel FOV", hasGear: true),
            Check("Viewmodel XYZ", hasGear: true)),
        new CardViewModel("Camera",
            Check("Override FOV", hasGear: true),
            Check("Aspect ratio", hasGear: true),
            Check("View punch", hasGear: true))
    };

    private ObservableCollection<CardViewModel> BuildWorldLeft() => new()
    {
        new CardViewModel("World modulation",
            Check("Walls", hasSwatch: true, swatchHex: "#7C858E", hasGear: true),
            Check("Lightning", hasSwatch: true, hasGear: true),
            Check("Skybox", hasSwatch: true, swatchHex: "#7C858E"),
            Check("3d Skybox", hasSwatch: true),
            Check("Ambient", hasSwatch: true),
            Single("Exposure", 0.00, -5, 5, "0.00", 0.05),
            Check("Bloom", hasSwatch: true, hasGear: true),
            Check("Depth of field", hasGear: true),
            Drop("Skybox", "Default", new[] { "Default", "Custom", "Night", "Sunset" }))
    };

    private ObservableCollection<CardViewModel> BuildWorldRight() => new()
    {
        new CardViewModel("Effects modulation",
            Check("Colorize impacts", hasSwatch: true),
            Check("Colorize explosion", hasSwatch: true),
            Check("Colorize fire", hasSwatch: true),
            Check("Colorize smoke", hasSwatch: true))
    };
}
