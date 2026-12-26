using System.Collections.ObjectModel;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;
using MidnightReplica.ViewModels.Pages;

namespace MidnightReplica.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly NavigationService _navigation = new();
    private readonly Dictionary<PageId, PageViewModelBase> _pages;
    private readonly List<SearchResult> _searchIndex;

    private PageViewModelBase _currentPage;
    private PageId _currentPageId = PageId.Aimbot;
    private bool _isSearchOpen;
    private string _searchText = string.Empty;
    private bool _isShareOpen;
    private string _shareCode = string.Empty;
    private bool _isSettingsOpen;

    public MainViewModel(string? configDirectory = null)
    {
        _pages = new Dictionary<PageId, PageViewModelBase>
        {
            [PageId.Aimbot] = new AimbotPageViewModel(),
            [PageId.Players] = new PlayersPageViewModel(),
            [PageId.Items] = new ItemsPageViewModel(),
            [PageId.ViewSettings] = new ViewSettingsPageViewModel(),
            [PageId.Hud] = new HudPageViewModel(),
            [PageId.Main] = new MainPageViewModel(),
            [PageId.Movement] = new MovementPageViewModel(),
            [PageId.Inventory] = new InventoryPageViewModel(),
            [PageId.Grenades] = new GrenadesPageViewModel()
        };

        ConfigDialog = new ConfigDialogViewModel();
        var configStore = new ConfigStore(configDirectory);
        var settingsManager = new SettingsManager(_pages, Settings);
        _pages[PageId.Configs] = new ConfigsPageViewModel(configStore, settingsManager, ConfigDialog);

        _currentPage = _pages[PageId.Aimbot];
        _searchIndex = BuildSearchIndex();

        foreach (var page in _pages.Values)
        {
            page.PropertyChanged += OnPagePropertyChanged;
        }

        ((MainPageViewModel)_pages[PageId.Main]).UnloadRequested += () => UnloadRequested?.Invoke();
        Navigation = new NavigationViewModel(_navigation);
        _navigation.Navigated += OnNavigated;

        OpenSearchCommand = new RelayCommand(OpenSearch);
        CloseSearchCommand = new RelayCommand(CloseSearch);
        OpenShareCommand = new RelayCommand(() => IsShareOpen = true);
        CloseShareCommand = new RelayCommand(() => IsShareOpen = false);
        ImportShareCommand = new RelayCommand(ImportShare);
        ToggleSettingsCommand = new RelayCommand(() => IsSettingsOpen = !IsSettingsOpen);
        CloseSettingsCommand = new RelayCommand(() => IsSettingsOpen = false);
        UnloadCommand = new RelayCommand(() => UnloadRequested?.Invoke());
        OpenSearchResultCommand = new RelayCommand(OpenSearchResult);
    }

    public NavigationViewModel Navigation { get; }
    public OverlaySettings Settings { get; } = new();
    public ConfigDialogViewModel ConfigDialog { get; }
    public ObservableCollection<SearchResult> SearchResults { get; } = new();

    public PageViewModelBase CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public bool IsSearchOpen
    {
        get => _isSearchOpen;
        set
        {
            if (SetProperty(ref _isSearchOpen, value))
            {
                OnPropertyChanged(nameof(IsNormalView));
            }
        }
    }

    public bool IsNormalView => !IsSearchOpen;

    public bool IsWeaponInfoOpen => CurrentPage is AimbotPageViewModel aimbot && aimbot.IsWeaponInfoOpen;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                UpdateSearchResults();
            }
        }
    }

    public bool IsShareOpen
    {
        get => _isShareOpen;
        set => SetProperty(ref _isShareOpen, value);
    }

    public string ShareCode
    {
        get => _shareCode;
        set => SetProperty(ref _shareCode, value);
    }

    public bool IsSettingsOpen
    {
        get => _isSettingsOpen;
        set => SetProperty(ref _isSettingsOpen, value);
    }

    public ICommand OpenSearchCommand { get; }
    public ICommand CloseSearchCommand { get; }
    public ICommand OpenShareCommand { get; }
    public ICommand CloseShareCommand { get; }
    public ICommand ImportShareCommand { get; }
    public ICommand ToggleSettingsCommand { get; }
    public ICommand CloseSettingsCommand { get; }
    public ICommand UnloadCommand { get; }
    public ICommand OpenSearchResultCommand { get; }

    public event Action? UnloadRequested;

    public void OpenPageForDiagnostics(PageId pageId, int tabIndex = 0)
    {
        Navigation.Select(pageId);
        _navigation.NavigateInitial(pageId);
        _pages[pageId].SelectTab(tabIndex);
    }

    public PageViewModelBase GetPage(PageId pageId) => _pages[pageId];

    public void Select(PageId pageId, int tabIndex = 0)
    {
        Navigation.Select(pageId);
        _navigation.NavigateInitial(pageId);
        _pages[pageId].SelectTab(tabIndex);
    }

    public void SetWeaponCategory(int categoryIndex)
    {
        if (_pages[PageId.Aimbot] is AimbotPageViewModel aimbot &&
            categoryIndex >= 0 && categoryIndex < aimbot.WeaponCategories.Count)
        {
            aimbot.SelectedCategory = aimbot.WeaponCategories[categoryIndex];
        }
    }

    private void OnPagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (ReferenceEquals(sender, _pages[PageId.Aimbot]) && e.PropertyName == nameof(AimbotPageViewModel.IsWeaponInfoOpen))
        {
            OnPropertyChanged(nameof(IsWeaponInfoOpen));
        }
    }

    private void OnNavigated(PageId pageId)
    {
        _currentPageId = pageId;
        CurrentPage = _pages[pageId];
        OnPropertyChanged(nameof(IsWeaponInfoOpen));
        IsSearchOpen = false;
        IsShareOpen = false;
        IsSettingsOpen = false;
    }

    private void OpenSearch()
    {
        SearchText = string.Empty;
        IsShareOpen = false;
        IsSettingsOpen = false;
        Navigation.ClearSelection();
        IsSearchOpen = true;
    }

    private void CloseSearch()
    {
        IsSearchOpen = false;
        SearchText = string.Empty;
        Navigation.Select(_currentPageId);
    }

    private void ImportShare()
    {
        IsShareOpen = false;
        ShareCode = string.Empty;
    }

    private void OpenSearchResult(object? parameter)
    {
        if (parameter is not SearchResult result)
        {
            return;
        }

        Navigation.Select(result.PageId);
        _navigation.Navigate(result.PageId);
        _pages[result.PageId].SelectTab(result.TabIndex);
        IsSearchOpen = false;
    }

    private void UpdateSearchResults()
    {
        SearchResults.Clear();
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            return;
        }

        foreach (var result in _searchIndex.Where(r =>
                     r.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                     r.Subtitle.Contains(SearchText, StringComparison.OrdinalIgnoreCase)))
        {
            SearchResults.Add(result);
        }
    }

    private static List<SearchResult> BuildSearchIndex()
    {
        var entries = new (string Title, string Subtitle, PageId Page, int Tab)[]
        {
            ("Aimbot", "Combat", PageId.Aimbot, 0), ("Enable aimbot", "Combat / Aimbot", PageId.Aimbot, 0),
            ("Auto-fire", "Combat / Aimbot", PageId.Aimbot, 0), ("Auto-stop", "Combat / Aimbot", PageId.Aimbot, 0),
            ("Humanize", "Combat / Weapons", PageId.Aimbot, 1), ("Hitboxes", "Combat / Weapons", PageId.Aimbot, 1),
            ("Hitchance", "Combat / Weapons", PageId.Aimbot, 1), ("Triggerbot", "Combat / Weapons", PageId.Aimbot, 1),
            ("Recoil", "Combat / Aimbot", PageId.Aimbot, 0), ("pSilent", "Combat / Weapons", PageId.Aimbot, 1),
            ("Players", "Visuals", PageId.Players, 0), ("Enemies ESP", "Visuals / Players", PageId.Players, 0),
            ("Teammates ESP", "Visuals / Players", PageId.Players, 1), ("Chams", "Visuals / Players", PageId.Players, 0),
            ("Glow", "Visuals / Players", PageId.Players, 0), ("Offscreen", "Visuals / Players", PageId.Players, 0),
            ("Items", "Visuals", PageId.Items, 0), ("Projectile", "Visuals / Items", PageId.Items, 1),
            ("C4 Bomb", "Visuals / Items", PageId.Items, 2), ("Trajectory", "Visuals / Items", PageId.Items, 1),
            ("View", "Visuals", PageId.ViewSettings, 0), ("Gloves chams", "Visuals / View", PageId.ViewSettings, 0),
            ("Viewmodel chams", "Visuals / View", PageId.ViewSettings, 0), ("World modulation", "Visuals / View", PageId.ViewSettings, 1),
            ("Hud", "Visuals", PageId.Hud, 0), ("Radar", "Visuals / Hud", PageId.Hud, 0),
            ("Hit marker", "Visuals / Hud", PageId.Hud, 0), ("Removals", "Visuals / Hud", PageId.Hud, 0),
            ("Main", "Misc", PageId.Main, 0), ("Trusted mode", "Misc / Main", PageId.Main, 0),
            ("Streaming mode", "Misc / Main", PageId.Main, 0), ("Clan Tag", "Misc / Main", PageId.Main, 0),
            ("Movement", "Misc", PageId.Movement, 0), ("Bunny Hop", "Misc / Movement", PageId.Movement, 0),
            ("Auto-strafe", "Misc / Movement", PageId.Movement, 0), ("Edge Jump", "Misc / Movement", PageId.Movement, 0),
            ("Inventory", "Cloud", PageId.Inventory, 0), ("Grenades", "Cloud", PageId.Grenades, 0),
            ("Drafts", "Cloud / Grenades", PageId.Grenades, 0), ("Subscriptions", "Cloud / Grenades", PageId.Grenades, 1),
            ("Grenade settings", "Cloud / Grenades", PageId.Grenades, 3), ("Configs", "Cloud", PageId.Configs, 0),
            ("Share code", "Cloud / Configs", PageId.Configs, 0), ("Language", "Settings", PageId.Configs, 0)
        };

        return entries.Select(e => new SearchResult(e.Title, e.Subtitle, e.Page, e.Tab)).ToList();
    }
}
