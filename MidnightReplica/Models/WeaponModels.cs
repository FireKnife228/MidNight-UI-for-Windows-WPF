using System.Collections.ObjectModel;
using MidnightReplica.Core;

namespace MidnightReplica.Models;

public sealed class PageTab : ObservableObject
{
    private bool _isSelected;

    public PageTab(string title, bool isSelected = false)
    {
        Title = title;
        _isSelected = isSelected;
    }

    public string Title { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

public sealed class WeaponItem : ObservableObject
{
    private bool _isSelected;

    public WeaponItem(string name, string iconKey, string group)
    {
        Name = name;
        IconKey = iconKey;
        Group = group;
    }

    public string Name { get; }
    public string IconKey { get; }
    public string Group { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

public sealed class WeaponCategory : ObservableObject
{
    private bool _isSelected;

    public WeaponCategory(string title, IEnumerable<WeaponItem> weapons)
    {
        Title = title;
        Weapons = new ObservableCollection<WeaponItem>(weapons);
    }

    public string Title { get; }
    public ObservableCollection<WeaponItem> Weapons { get; }
    public string InfoKey => Title;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
