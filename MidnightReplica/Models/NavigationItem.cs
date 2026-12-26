using MidnightReplica.Core;

namespace MidnightReplica.Models;

public sealed class NavigationItem : ObservableObject
{
    private bool _isSelected;

    public NavigationItem(string title, PageId pageId, string iconKey)
    {
        Title = title;
        PageId = pageId;
        IconKey = iconKey;
    }

    public string Title { get; }
    public PageId PageId { get; }
    public string IconKey { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
