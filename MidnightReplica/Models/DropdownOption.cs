namespace MidnightReplica.Models;

public sealed class DropdownOption : SettingItem
{
    private string _selectedItem;

    public DropdownOption(
        string label,
        IEnumerable<string> items,
        string? selectedItem = null,
        bool hasGear = false,
        bool hasKeybind = false,
        bool hasInfo = false)
        : base(label)
    {
        Items = items.ToList();
        _selectedItem = selectedItem ?? Items.FirstOrDefault() ?? string.Empty;
        HasGear = hasGear;
        HasKeybind = hasKeybind;
        HasInfo = hasInfo;
    }

    public IReadOnlyList<string> Items { get; }
    public bool HasGear { get; }
    public bool HasKeybind { get; }
    public bool HasInfo { get; }

    public string SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }
}
