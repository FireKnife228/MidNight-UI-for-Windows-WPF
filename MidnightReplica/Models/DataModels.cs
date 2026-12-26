using System.Windows.Media;
using MidnightReplica.Core;

namespace MidnightReplica.Models;

public sealed class InventoryItem : ObservableObject
{
    private string _title;
    private int _price;
    private bool _isEditing;
    private bool _isSelected;

    public InventoryItem(int price, string title, string? imageFile, Color rarity, string glyph = "")
    {
        _price = price;
        _title = title;
        ImageFile = imageFile;
        Glyph = glyph;
        RarityBrush = new SolidColorBrush(rarity);
        RarityBrush.Freeze();
    }

    public string? ImageFile { get; }
    public string Glyph { get; }
    public int Order { get; set; }
    public Brush RarityBrush { get; }
    public ImageSource? ImageSource => ImageFile is null ? null : AssetLoader.Image(ImageFile);

    public int Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

/// <summary>Saved config file shown on the Configs page.</summary>
public sealed class ConfigItem : ObservableObject
{
    private string _name;
    private string _modified;
    private bool _isActive;

    public ConfigItem(string name, string modified, string filePath, DateTime savedUtc, bool isActive = false)
    {
        _name = name;
        _modified = modified;
        FilePath = filePath;
        SavedUtc = savedUtc;
        _isActive = isActive;
    }

    public string FilePath { get; }
    public DateTime SavedUtc { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Modified
    {
        get => _modified;
        set => SetProperty(ref _modified, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }
}

public sealed class SearchResult
{
    public SearchResult(string title, string subtitle, PageId pageId, int tabIndex = 0)
    {
        Title = title;
        Subtitle = subtitle;
        PageId = pageId;
        TabIndex = tabIndex;
    }

    public string Title { get; }
    public string Subtitle { get; }
    public PageId PageId { get; }
    public int TabIndex { get; }
}
