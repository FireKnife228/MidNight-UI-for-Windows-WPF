using MidnightReplica.Models;

namespace MidnightReplica.Core;

/// <summary>Owns the selected overlay page and notifies the shell when navigation happens.</summary>
public sealed class NavigationService
{
    public PageId CurrentPage { get; private set; } = PageId.Aimbot;

    public event Action<PageId>? Navigated;

    public void Navigate(PageId page)
    {
        if (CurrentPage == page)
        {
            return;
        }

        CurrentPage = page;
        Navigated?.Invoke(page);
    }

    public void NavigateInitial(PageId page)
    {
        CurrentPage = page;
        Navigated?.Invoke(page);
    }
}
