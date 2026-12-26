using System.Collections.ObjectModel;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels;

public sealed class NavigationViewModel : ObservableObject
{
    private readonly NavigationService _navigation;
    private readonly List<NavigationItem> _allItems = new();

    public NavigationViewModel(NavigationService navigation)
    {
        _navigation = navigation;
        NavigateCommand = new RelayCommand(Navigate);

        var sections = new[]
        {
            new MenuSection("Combat", new[]
            {
                new NavigationItem("Aimbot", PageId.Aimbot, "IconNavAimbot")
            }),
            new MenuSection("Visuals", new[]
            {
                new NavigationItem("Players", PageId.Players, "IconNavPlayers"),
                new NavigationItem("Items", PageId.Items, "IconNavItems"),
                new NavigationItem("View", PageId.ViewSettings, "IconNavView"),
                new NavigationItem("Hud", PageId.Hud, "IconNavHud")
            }),
            new MenuSection("Misc", new[]
            {
                new NavigationItem("Main", PageId.Main, "IconNavMain"),
                new NavigationItem("Movement", PageId.Movement, "IconNavMovement")
            }),
            new MenuSection("Cloud", new[]
            {
                new NavigationItem("Inventory", PageId.Inventory, "IconNavInventory"),
                new NavigationItem("Grenades", PageId.Grenades, "IconNavGrenades"),
                new NavigationItem("Configs", PageId.Configs, "IconNavConfigs")
            })
        };

        foreach (var section in sections)
        {
            Sections.Add(section);
            _allItems.AddRange(section.Items);
        }

        Select(PageId.Aimbot);
    }

    public ObservableCollection<MenuSection> Sections { get; } = new();
    public ICommand NavigateCommand { get; }

    public void Select(PageId pageId)
    {
        foreach (var item in _allItems)
        {
            item.IsSelected = item.PageId == pageId;
        }
    }

    /// <summary>Drops the sidebar highlight (the reference shows none while global search is open).</summary>
    public void ClearSelection()
    {
        foreach (var item in _allItems)
        {
            item.IsSelected = false;
        }
    }

    private void Navigate(object? parameter)
    {
        if (parameter is not NavigationItem item)
        {
            return;
        }

        Select(item.PageId);
        _navigation.Navigate(item.PageId);
    }
}
