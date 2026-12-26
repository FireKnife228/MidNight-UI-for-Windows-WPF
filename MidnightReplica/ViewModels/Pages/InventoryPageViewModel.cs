using System.Collections.ObjectModel;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class InventoryPageViewModel : PageViewModelBase
{
    private readonly List<InventoryItem> _seed = new();
    private string _sortOption = "Newest";
    private int _nextOrder;

    public InventoryPageViewModel()
    {
        AddCommand = new RelayCommand(AddItem);
        ReloadCommand = new RelayCommand(ResetItems);
        SelectAllCommand = new RelayCommand(SelectAll);
        DeleteCommand = new RelayCommand(DeleteItem);
        EditCommand = new RelayCommand(EditItem);
        ToggleSelectCommand = new RelayCommand(ToggleSelect);
        ResetItems();
    }

    public ObservableCollection<InventoryItem> Items { get; } = new();
    public IReadOnlyList<string> SortOptions { get; } = new[] { "Newest", "Oldest", "Price" };

    public string SortOption
    {
        get => _sortOption;
        set
        {
            if (SetProperty(ref _sortOption, value))
            {
                ApplySort();
            }
        }
    }

    public ICommand AddCommand { get; }
    public ICommand ReloadCommand { get; }
    public ICommand SelectAllCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand ToggleSelectCommand { get; }

    private static void ToggleSelect(object? parameter)
    {
        if (parameter is InventoryItem item)
        {
            item.IsSelected = !item.IsSelected;
        }
    }

    private void ResetItems()
    {
        _seed.Clear();
        _seed.AddRange(BuildSeed());
        _nextOrder = _seed.Count;
        Items.Clear();
        foreach (var item in _seed)
        {
            Items.Add(item);
        }

        if (SortOption != "Newest")
        {
            ApplySort();
        }
    }

    private void AddItem()
    {
        var item = new InventoryItem(0, "New item", null, Hex("#5E98D9"), "＋")
        {
            Order = _nextOrder++,
            IsEditing = true
        };
        Items.Insert(0, item);
    }

    private void SelectAll()
    {
        var select = Items.Any(i => !i.IsSelected);
        foreach (var item in Items)
        {
            item.IsSelected = select;
        }
    }

    private void DeleteItem(object? parameter)
    {
        if (parameter is InventoryItem item)
        {
            Items.Remove(item);
        }
    }

    private static void EditItem(object? parameter)
    {
        if (parameter is InventoryItem item)
        {
            item.IsEditing = !item.IsEditing;
        }
    }

    private void ApplySort()
    {
        IEnumerable<InventoryItem> ordered = SortOption switch
        {
            "Oldest" => Items.OrderByDescending(i => i.Order),
            "Price" => Items.OrderByDescending(i => i.Price).ThenBy(i => i.Order),
            _ => Items.OrderBy(i => i.Order)
        };

        var list = ordered.ToList();
        Items.Clear();
        foreach (var item in list)
        {
            Items.Add(item);
        }
    }

    private static IEnumerable<InventoryItem> BuildSeed()
    {
        var blue = Hex("#5E98D9");
        var purple = Hex("#8847FF");
        var pink = Hex("#D32CE6");
        var red = Hex("#EB4B4B");

        var data = new (int Price, string Title, string Image, System.Windows.Media.Color Rarity)[]
        {
            (1000, "Отличный выстрел", "inventory_01.png", blue),
            (1000, "Желаю крепкой хватки", "inventory_02.png", purple),
            (4994, "EZ", "inventory_03.png", purple),
            (1000, "Чёрная вспышка (голографическая)", "inventory_04.png", blue),
            (17, "Беглянка Салли | Просмотр", "inventory_05.png", purple),
            (437, "Опустошитель", "inventory_06.png", pink),
            (1124, "Опустошитель", "inventory_07.png", pink),
            (1124, "Хромовая пушка", "inventory_08.png", red),
            (31, "Волны", "inventory_09.png", red),
            (1903, "Туннельные твари", "inventory_10.png", purple),
            (169, "Призменная застройка", "inventory_11.png", purple),
            (176, "Хроматическая аберрация", "inventory_12.png", purple),
            (1068, "Неоновая гончая", "inventory_06.png", purple),
            (47, "Ледяной змей", "inventory_07.png", blue),
            (259, "Кибер-дракон", "inventory_08.png", blue),
            (1, "Пустынный орёл", "inventory_09.png", blue)
        };

        return data.Select((d, index) => new InventoryItem(d.Price, d.Title, d.Image, d.Rarity) { Order = index });
    }
}
