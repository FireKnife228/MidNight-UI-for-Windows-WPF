using System.Collections.ObjectModel;

namespace MidnightReplica.Models;

public sealed class MenuSection
{
    public MenuSection(string title, IEnumerable<NavigationItem> items)
    {
        Title = title;
        Items = new ObservableCollection<NavigationItem>(items);
    }

    public string Title { get; }
    public ObservableCollection<NavigationItem> Items { get; }
}
