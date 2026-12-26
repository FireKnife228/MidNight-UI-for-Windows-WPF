using System.Collections.ObjectModel;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class GrenadesPageViewModel : PageViewModelBase
{
    private bool _isDrafts = true;
    private bool _isSubscriptions;
    private bool _isSearch;
    private bool _isSettings;
    private bool _hasDrafts;
    private string _searchText = string.Empty;
    private string _selectedTag = "cs_alpine";
    private string _selectedFilter = "All";
    private string _sortOption = "Newest";

    public GrenadesPageViewModel()
    {
        AddDraftCommand = new RelayCommand(AddDraft);
        ClearSearchCommand = new RelayCommand(() => SearchText = string.Empty);
        SettingsCards = new ObservableCollection<CardViewModel>
        {
            new("Settings",
                Check("Enable"),
                KeyRow("Record key"),
                Check("Auto-align"),
                Check("Auto-aiming"),
                Single("Auto-aiming fov", 1.50, 0, 4.75, "0.00", 0.01),
                Single("Smooth", 50.00, 0, 100, "0.00", 0.1),
                Single("Render distance", 1000.0, 100, 1000, "0.0", 1),
                Single("Out of screen radius", 250.0, 0, 1400, "0.0", 1))
        };
        AddTabs("DRAFTS", "SUBSCRIPTIONS", "SEARCH", "SETTINGS");
    }

    public ObservableCollection<string> Drafts { get; } = new();
    public ObservableCollection<CardViewModel> SettingsCards { get; }
    public IReadOnlyList<string> TagOptions { get; } = new[] { "cs_alpine", "cs_mirage", "cs_inferno", "cs_dust2" };
    public IReadOnlyList<string> SortOptions { get; } = new[] { "Newest", "Oldest", "Popular" };
    public IReadOnlyList<string> FilterOptions { get; } = new[] { "All", "Grenades", "Smokes", "Molotovs", "Favorites" };

    public bool IsDrafts { get => _isDrafts; private set => SetProperty(ref _isDrafts, value); }
    public bool IsSubscriptions { get => _isSubscriptions; private set => SetProperty(ref _isSubscriptions, value); }
    public bool IsSearch { get => _isSearch; private set => SetProperty(ref _isSearch, value); }
    public bool IsSettings { get => _isSettings; private set => SetProperty(ref _isSettings, value); }
    public bool HasDrafts { get => _hasDrafts; private set => SetProperty(ref _hasDrafts, value); }

    public string SearchText { get => _searchText; set => SetProperty(ref _searchText, value); }
    public string SelectedTag { get => _selectedTag; set => SetProperty(ref _selectedTag, value); }
    public string SelectedFilter { get => _selectedFilter; set => SetProperty(ref _selectedFilter, value); }
    public string SortOption { get => _sortOption; set => SetProperty(ref _sortOption, value); }

    public ICommand AddDraftCommand { get; }
    public ICommand ClearSearchCommand { get; }

    protected override void OnTabChanged()
    {
        if (Tabs.Count < 4)
        {
            return;
        }

        IsDrafts = ReferenceEquals(SelectedTab, Tabs[0]);
        IsSubscriptions = ReferenceEquals(SelectedTab, Tabs[1]);
        IsSearch = ReferenceEquals(SelectedTab, Tabs[2]);
        IsSettings = ReferenceEquals(SelectedTab, Tabs[3]);
    }

    private void AddDraft()
    {
        Drafts.Add($"Draft #{Drafts.Count + 1}");
        HasDrafts = Drafts.Count > 0;
    }
}
