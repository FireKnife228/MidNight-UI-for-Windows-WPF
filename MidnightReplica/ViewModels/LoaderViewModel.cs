using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels;

public sealed class LoaderViewModel : ObservableObject
{
    private readonly DispatcherTimer _loadingTimer;
    private string _selectedProfile = "1";
    private bool _spoiler;
    private bool _isLoading;
    private bool _isSettingsOpen;

    public LoaderViewModel()
    {
        Profiles.Add("1");
        NewProfileCommand = new RelayCommand(AddProfile);
        StartCommand = new RelayCommand(StartLoading);
        ToggleSettingsCommand = new RelayCommand(() => IsSettingsOpen = !IsSettingsOpen);
        _loadingTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1300) };
        _loadingTimer.Tick += OnLoadingTick;
    }

    public ObservableCollection<string> Profiles { get; } = new();
    public OverlaySettings Settings { get; } = new();

    public string Status => "UNDETECTED";
    public string DaysLeft => "70";
    public string LastUpdate => "21.12.2026";
    public string GameTitle => "Counter-Strike 2";

    public string SelectedProfile
    {
        get => _selectedProfile;
        set => SetProperty(ref _selectedProfile, value);
    }

    public bool Spoiler
    {
        get => _spoiler;
        set => SetProperty(ref _spoiler, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    public bool IsSettingsOpen
    {
        get => _isSettingsOpen;
        set => SetProperty(ref _isSettingsOpen, value);
    }

    public ICommand NewProfileCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand ToggleSettingsCommand { get; }

    public event Action? LoadingFinished;

    public void ResetAfterLoading()
    {
        _loadingTimer.Stop();
        IsLoading = false;
        IsSettingsOpen = false;
    }

    /// <summary>Freezes the loader on a chosen reference state (used by the screenshot harness).</summary>
    public void SetStateForCapture(bool spoiler, bool loading, bool settingsOpen = false)
    {
        _loadingTimer.Stop();
        Spoiler = spoiler;
        IsLoading = loading;
        IsSettingsOpen = settingsOpen;
    }

    private void AddProfile()
    {
        var next = (Profiles.Count + 1).ToString();
        Profiles.Add(next);
        SelectedProfile = next;
    }

    private void StartLoading()
    {
        if (IsLoading)
        {
            return;
        }

        IsSettingsOpen = false;
        IsLoading = true;
        _loadingTimer.Start();
    }

    private void OnLoadingTick(object? sender, EventArgs e)
    {
        _loadingTimer.Stop();
        LoadingFinished?.Invoke();
    }
}
