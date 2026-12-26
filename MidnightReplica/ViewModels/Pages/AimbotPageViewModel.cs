using System.Collections.ObjectModel;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class AimbotPageViewModel : PageViewModelBase
{
    private bool _isGlobals = true;
    private bool _isWeapons;
    private bool _isWeaponInfoOpen;
    private WeaponCategory _selectedCategory;

    public AimbotPageViewModel()
    {
        AddTabs("GLOBALS", "WEAPONS");
        BuildCategories();
        _selectedCategory = WeaponCategories[0];
        _selectedCategory.IsSelected = true;

        SelectWeaponCommand = new RelayCommand(SelectWeapon);
        SelectCategoryCommand = new RelayCommand(p =>
        {
            if (p is WeaponCategory category)
            {
                SelectedCategory = category;
            }
        });
        ToggleWeaponInfoCommand = new RelayCommand(() => IsWeaponInfoOpen = !IsWeaponInfoOpen);
        CloseWeaponInfoCommand = new RelayCommand(() => IsWeaponInfoOpen = false);
        // GLOBALS cards were already built by OnTabChanged when AddTabs selected the first tab.
    }

    public ObservableCollection<CardViewModel> LeftCards { get; } = new();
    public ObservableCollection<CardViewModel> RightCards { get; } = new();
    public ObservableCollection<WeaponCategory> WeaponCategories { get; } = new();
    public ObservableCollection<WeaponItem> VisibleWeapons => _selectedCategory.Weapons;

    public bool IsGlobals
    {
        get => _isGlobals;
        private set => SetProperty(ref _isGlobals, value);
    }

    public bool IsWeapons
    {
        get => _isWeapons;
        private set => SetProperty(ref _isWeapons, value);
    }

    public WeaponCategory SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (ReferenceEquals(_selectedCategory, value) || value is null)
            {
                return;
            }

            _selectedCategory.IsSelected = false;
            _selectedCategory = value;
            _selectedCategory.IsSelected = true;
            OnPropertyChanged();
            OnPropertyChanged(nameof(VisibleWeapons));
            IsWeaponInfoOpen = false;
        }
    }

    public bool IsWeaponInfoOpen
    {
        get => _isWeaponInfoOpen;
        set => SetProperty(ref _isWeaponInfoOpen, value);
    }

    public ICommand SelectWeaponCommand { get; }
    public ICommand SelectCategoryCommand { get; }
    public ICommand ToggleWeaponInfoCommand { get; }
    public ICommand CloseWeaponInfoCommand { get; }

    protected override void OnTabChanged()
    {
        var weapons = Tabs.Count > 1 && ReferenceEquals(SelectedTab, Tabs[1]);
        IsGlobals = !weapons;
        IsWeapons = weapons;
        IsWeaponInfoOpen = false;

        if (weapons)
        {
            BuildWeapons();
        }
        else
        {
            BuildGlobals();
        }
    }

    private void BuildGlobals()
    {
        LeftCards.Clear();
        RightCards.Clear();

        // Cards are built after the tab switch, so the build scope is "GLOBALS" here.

        LeftCards.Add(new CardViewModel("Aimbot",
            Check("Enable", hasKeybind: true),
            Check("Auto-fire", hasKeybind: true, hasGear: true),
            Check("Auto-stop"),
            Check("Auto-scope"),
            Check("Disable aimbot while flashed"),
            Check("Disable aimbot through smoke"),
            Range("Switch target delay", 0.200, 0.250, 0, 0.8),
            Drop("Multipoint", "Off", new[] { "Off", "2x", "3x", "4x", "5x", "6x" }, hasGear: true),
            Single("Mouse lock percentage x", 1.000, 0, 1, "0.000", 0.001),
            Single("Mouse lock percentage y", 1.000, 0, 1, "0.000", 0.001)));

        RightCards.Add(new CardViewModel("Triggerbot",
            Check("Enable", hasKeybind: true),
            Check("Disable triggerbot while flashed"),
            Check("Disable triggerbot through smoke")));

        RightCards.Add(new CardViewModel("Recoil",
            Check("Enable"),
            Check("Return crosshair"),
            Single("Start bullet", 1, 1, 10, "0", 1),
            Single("X Axis", 1.00, 0, 1, "0.00", 0.01),
            Single("Y Axis", 1.00, 0, 1, "0.00", 0.01),
            Single("Smooth", 1.00, 0, 10, "0.00", 0.01)));
    }

    private void BuildWeapons()
    {
        LeftCards.Clear();
        RightCards.Clear();

        LeftCards.Add(new CardViewModel("Aimbot",
            Check("Enable"),
            Drop("Hitboxes", "Head, Chest, Stomach", "Head, Chest, Stomach", "Head, Chest, Stomach, Arms, Legs"),
            Check("Ignore jump"),
            Check("Non sticky"),
            Check("Humanize", hasGear: true),
            Drop("Fov type", "Static", "Static", "Dynamic"),
            Drop("Smooth type", "Decrease", "Decrease", "Increase", "Static"),
            Range("Reaction time", 0.200, 0.250, 0, 0.6)));

        LeftCards.Add(new CardViewModel("Settings",
            Single("FOV", 1.5, 0.5, 10, "0.0", 0.1),
            Single("Smooth", 30.0, 0, 120, "0.0", 0.5),
            Single("Recoil FOV", 3.0, 0, 20, "0.0", 0.1),
            Single("Recoil Smooth", 45.0, 0, 180, "0.0", 1),
            Single("Recoil Start", 1, 1, 20, "0", 1),
            Single("Aimbot Stop", 150, 0, 450, "0", 5),
            Single("Recoil X Axis", 1.10, 0, 2, "0.00", 0.01),
            Single("Recoil Y Axis", 1.10, 0, 2, "0.00", 0.01)));

        RightCards.Add(new CardViewModel("Triggerbot",
            Check("Enable"),
            Drop("Hitboxes", "Head, Chest, Stomach", "Head, Chest, Stomach", "Head, Chest, Stomach, Arms, Legs"),
            Drop("Type", "Normal", "Normal", "Random", "Combo"),
            Check("Only zoom"),
            Single("Hitchance", 50, 0, 100, "0", 1),
            Range("Delay before shot", 0.000, 0.000, 0, 0.2),
            Range("Delay between shots", 0.200, 0.250, 0, 0.8),
            Range("Reaction time", 0.200, 0.250, 0, 0.8),
            Check("Fake shots"),
            Range("Fake shots count", 1, 3, 1, 5, "0", 1),
            Check("Auto wall", hasGear: true),
            Single("Min damage", 1, 1, 100, "0", 1)));

        RightCards.Add(new CardViewModel("Delays",
            Drop("Type", "Combo", new[] { "Combo", "Instant", "Random" }, hasInfo: true),
            Range("Time", 0.040, 0.055, 0, 0.2)));

        RightCards.Add(new CardViewModel("Auto wall",
            Check("Enable", hasKeybind: true),
            Single("Min damage", 1, 1, 100, "0", 1, hasGear: true),
            Check("Legit Auto Wall"),
            Range("Reaction time", 0.200, 0.250, 0, 0.6)));

        RightCards.Add(new CardViewModel("pSilent",
            Check("Enable"),
            Single("Fov", 0.00, 0, 1, "0.00", 0.01)));
    }

    private void SelectWeapon(object? parameter)
    {
        if (parameter is not WeaponItem weapon)
        {
            return;
        }

        var wasSelected = weapon.IsSelected;
        foreach (var category in WeaponCategories)
        {
            foreach (var item in category.Weapons)
            {
                item.IsSelected = false;
            }
        }

        weapon.IsSelected = !wasSelected;
    }

    private void BuildCategories()
    {
        WeaponCategories.Add(new WeaponCategory("Pistols", new[]
        {
            W("Glock-18", "IconWeaponPistol", "Pistols"), W("USP-S", "IconWeaponPistol", "Pistols"),
            W("P2000", "IconWeaponPistol", "Pistols"), W("Desert Eagle", "IconWeaponPistol", "Pistols"),
            W("P250", "IconWeaponPistol", "Pistols"), W("Five-SeveN", "IconWeaponPistol", "Pistols"),
            W("Tec-9", "IconWeaponPistol", "Pistols"), W("R8 Revolver", "IconWeaponPistol", "Pistols"),
            W("Dual Berettas", "IconWeaponDual", "Pistols"), W("CZ75-Auto", "IconWeaponPistol", "Pistols")
        }));
        WeaponCategories.Add(new WeaponCategory("Smgs", new[]
        {
            W("PP-Bizon", "IconWeaponSmg", "Smgs"), W("MAC-10", "IconWeaponSmg", "Smgs"),
            W("MP5-SD", "IconWeaponSmg", "Smgs"), W("MP7", "IconWeaponSmg", "Smgs"),
            W("MP9", "IconWeaponSmg", "Smgs"), W("P90", "IconWeaponSmg", "Smgs"),
            W("UMP-45", "IconWeaponSmg", "Smgs")
        }));
        WeaponCategories.Add(new WeaponCategory("Rifles", new[]
        {
            W("AK-47", "IconWeaponRifle", "Rifles"), W("M4A4", "IconWeaponRifle", "Rifles"),
            W("M4A1-S", "IconWeaponRifle", "Rifles"), W("AUG", "IconWeaponRifle", "Rifles"),
            W("SG 553", "IconWeaponRifle", "Rifles"), W("FAMAS", "IconWeaponRifle", "Rifles"),
            W("Galil AR", "IconWeaponRifle", "Rifles")
        }));
        WeaponCategories.Add(new WeaponCategory("Snipers", new[]
        {
            W("SSG 08", "IconWeaponSniper", "Snipers"), W("AWP", "IconWeaponSniper", "Snipers"),
            W("G3SG1", "IconWeaponSniper", "Snipers"), W("SCAR-20", "IconWeaponSniper", "Snipers")
        }));
        WeaponCategories.Add(new WeaponCategory("Shotguns", new[]
        {
            W("MAG-7", "IconWeaponShotgun", "Shotguns"), W("Nova", "IconWeaponShotgun", "Shotguns"),
            W("Sawed-Off", "IconWeaponShotgun", "Shotguns"), W("XM1014", "IconWeaponShotgun", "Shotguns")
        }));
        WeaponCategories.Add(new WeaponCategory("Machine guns", new[]
        {
            W("M249", "IconWeaponMachinegun", "Machine guns"), W("Negev", "IconWeaponMachinegun", "Machine guns")
        }));
    }

    private static WeaponItem W(string name, string icon, string group) => new(name, icon, group);
}
