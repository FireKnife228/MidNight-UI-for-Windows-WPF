using System.Collections.ObjectModel;

namespace MidnightReplica.Models;

public sealed class CardViewModel
{
    public CardViewModel(string header, params object[] items)
    {
        Header = header;
        Items = new ObservableCollection<object>(items);
    }

    public string Header { get; }
    public ObservableCollection<object> Items { get; }
}
