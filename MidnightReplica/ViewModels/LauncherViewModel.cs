using System.Windows.Input;
using System.Windows.Threading;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels;

public enum LauncherStage
{
    Connecting,
    Loading,
    Initializing,
    SigningIn
}

/// <summary>Drives the 350x512 connection window through its four observed states.</summary>
public sealed class LauncherViewModel : ObservableObject
{
    private const double TrackWidth = 238.0;

    private readonly DispatcherTimer _timer;
    private DateTime _stageStart;
    private LauncherStage _stage;
    private double _progress;
    private bool _completed;

    private bool _settingsOpen;

    public LauncherViewModel()
    {
        SkipCommand = new RelayCommand(Advance);
        ToggleSettingsCommand = new RelayCommand(() => IsSettingsOpen = !IsSettingsOpen);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
        _timer.Tick += OnTick;
        Enter(LauncherStage.Connecting);
        _timer.Start();
    }

    public LauncherStage Stage
    {
        get => _stage;
        private set
        {
            if (SetProperty(ref _stage, value))
            {
                OnPropertyChanged(nameof(IsConnecting));
                OnPropertyChanged(nameof(IsLoading));
                OnPropertyChanged(nameof(IsInitializing));
                OnPropertyChanged(nameof(IsSigningIn));
            }
        }
    }

    public bool IsConnecting => Stage == LauncherStage.Connecting;
    public bool IsLoading => Stage == LauncherStage.Loading;
    public bool IsInitializing => Stage == LauncherStage.Initializing;
    public bool IsSigningIn => Stage == LauncherStage.SigningIn;
    public bool ShowsBadge => IsLoading || IsInitializing;
    public bool ShowsLogin => IsSigningIn;

    public double Progress
    {
        get => _progress;
        private set
        {
            if (SetProperty(ref _progress, value))
            {
                OnPropertyChanged(nameof(ProgressFillWidth));
                OnPropertyChanged(nameof(ProgressText));
                OnPropertyChanged(nameof(ProgressTextLeft));
            }
        }
    }

    public double ProgressFillWidth => TrackWidth * Math.Clamp(Progress / 100.0, 0, 1);
    public double ProgressTextLeft => 23 + ProgressFillWidth;
    public string ProgressText => $"{(int)Math.Round(Progress)}%";

    /// <summary>Shared preference model shown by the launcher's gear flyout.</summary>
    public OverlaySettings Settings { get; } = new();

    public bool IsSettingsOpen
    {
        get => _settingsOpen;
        set => SetProperty(ref _settingsOpen, value);
    }

    public ICommand SkipCommand { get; }
    public ICommand ToggleSettingsCommand { get; }

    public event Action? Completed;

    public void Advance()
    {
        switch (Stage)
        {
            case LauncherStage.Connecting:
                Enter(LauncherStage.Loading);
                break;
            case LauncherStage.Loading:
                Progress = 100;
                Enter(LauncherStage.Initializing);
                break;
            case LauncherStage.Initializing:
                Enter(LauncherStage.SigningIn);
                break;
            case LauncherStage.SigningIn:
                Complete();
                break;
        }
    }

    /// <summary>Freezes the animation on a chosen reference state (used by the screenshot harness).</summary>
    public void SetStageForCapture(LauncherStage stage, double progress = 0)
    {
        _timer.Stop();
        _stage = stage;
        _progress = progress;
        OnPropertyChanged(nameof(Stage));
        OnPropertyChanged(nameof(IsConnecting));
        OnPropertyChanged(nameof(IsLoading));
        OnPropertyChanged(nameof(IsInitializing));
        OnPropertyChanged(nameof(IsSigningIn));
        OnPropertyChanged(nameof(ShowsBadge));
        OnPropertyChanged(nameof(ShowsLogin));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(ProgressFillWidth));
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(ProgressTextLeft));
    }

    private void Enter(LauncherStage stage)
    {
        Stage = stage;
        _stageStart = DateTime.UtcNow;
        if (stage == LauncherStage.Loading)
        {
            Progress = 0;
        }

        OnPropertyChanged(nameof(ShowsBadge));
        OnPropertyChanged(nameof(ShowsLogin));
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var elapsed = (DateTime.UtcNow - _stageStart).TotalSeconds;
        switch (Stage)
        {
            case LauncherStage.Connecting when elapsed >= 1.3:
                Enter(LauncherStage.Loading);
                break;
            case LauncherStage.Loading:
                Progress = Math.Min(100, Progress + 100.0 / 36.0);
                if (Progress >= 100)
                {
                    Enter(LauncherStage.Initializing);
                }

                break;
            case LauncherStage.Initializing when elapsed >= 1.3:
                Enter(LauncherStage.SigningIn);
                break;
            case LauncherStage.SigningIn when elapsed >= 1.4:
                Complete();
                break;
        }
    }

    private void Complete()
    {
        if (_completed)
        {
            return;
        }

        _completed = true;
        _timer.Stop();
        Completed?.Invoke();
    }
}
