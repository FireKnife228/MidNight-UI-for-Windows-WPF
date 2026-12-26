using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MidnightReplica.Models;
using MidnightReplica.ViewModels;
using MidnightReplica.ViewModels.Pages;
using MidnightReplica.Views;

namespace MidnightReplica;

public partial class App : Application
{
    private LoaderWindow? _loaderWindow;
    private bool _switchingToLoader;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var args = e.Args;
        var start = ValueOf(args, "--start") ?? "launcher";
        var capturePath = ValueOf(args, "--capture");

        switch (start.ToLowerInvariant())
        {
            case "overlay":
                ShowOverlay(args, capturePath, fresh: true, navigate: true);
                break;
            case "loader":
                ShowDirectLoader(args, capturePath);
                break;
            case "dialog":
                ShowDirectDialog(capturePath);
                break;
            case "launcher":
            default:
                if (args.Length == 0)
                {
                    StartNormalFlow();
                }
                else
                {
                    ShowDirectLauncher(args, capturePath);
                }

                break;
        }
    }

    // ------------------------------------------------------------------ Normal user flow

    private void StartNormalFlow()
    {
        var launcherVm = new LauncherViewModel();
        var launcher = new LauncherWindow(launcherVm);
        launcher.Finished += () =>
        {
            var loader = CreateLoaderWindow();
            loader.Show();
            launcher.Close();
        };
        launcher.Show();
    }

    private LoaderWindow CreateLoaderWindow()
    {
        var vm = new LoaderViewModel();
        var loader = new LoaderWindow(vm);
        _loaderWindow = loader;
        vm.LoadingFinished += () =>
        {
            var dialog = new SuccessDialog { Owner = loader };
            // SuccessDialog closes itself via Close(), so ShowDialog() returns null: read Confirmed instead.
            dialog.ShowDialog();
            if (dialog.Confirmed)
            {
                ShowOverlay(Array.Empty<string>(), null, fresh: true, navigate: false);
                loader.Close();
            }
            else
            {
                vm.ResetAfterLoading();
            }
        };
        loader.Closed += (_, _) =>
        {
            if (ReferenceEquals(_loaderWindow, loader))
            {
                _loaderWindow = null;
            }
        };
        return loader;
    }

    private OverlayWindow ShowOverlay(string[] args, string? capturePath, bool fresh, bool navigate)
    {
        var vm = new MainViewModel(ValueOf(args, "--config-dir"));
        if (navigate)
        {
            ApplyOverlayArgs(vm, args);
        }

        var overlay = new OverlayWindow(vm);
        overlay.UnloadRequested += () =>
        {
            _switchingToLoader = true;
            var loader = CreateLoaderWindow();
            loader.Show();
            overlay.Close();
            _switchingToLoader = false;
        };
        overlay.Closed += (_, _) =>
        {
            if (!_switchingToLoader)
            {
                Shutdown();
            }
        };
        overlay.Show();
        if (!string.IsNullOrEmpty(capturePath))
        {
            ScheduleCapture(overlay, capturePath, 750);
        }

        return overlay;
    }

    private static void ApplyOverlayArgs(MainViewModel vm, string[] args)
    {
        var page = ParsePage(ValueOf(args, "--page"));
        var tab = ParseInt(ValueOf(args, "--tab"), 0);
        vm.Select(page, tab);

        if (page == PageId.Aimbot)
        {
            var category = ParseInt(ValueOf(args, "--category"), -1);
            if (category >= 0)
            {
                vm.SetWeaponCategory(category);
            }
        }

        if (HasFlag(args, "--info") && vm.GetPage(PageId.Aimbot) is AimbotPageViewModel aimbot)
        {
            aimbot.IsWeaponInfoOpen = true;
        }

        if (HasFlag(args, "--search"))
        {
            vm.OpenSearchCommand.Execute(null);
            var query = ValueOf(args, "--query");
            if (!string.IsNullOrEmpty(query))
            {
                vm.SearchText = query;
            }
        }

        if (HasFlag(args, "--share"))
        {
            vm.IsShareOpen = true;
        }

        if (HasFlag(args, "--settings"))
        {
            vm.IsSettingsOpen = true;
        }

        if (HasFlag(args, "--config-dialog") && vm.GetPage(PageId.Configs) is ConfigsPageViewModel configs)
        {
            vm.Select(PageId.Configs);
            configs.OpenCreateDialog();
        }
    }

    private static PageId ParsePage(string? page) => (page ?? "aimbot").ToLowerInvariant() switch
    {
        "players" => PageId.Players,
        "items" => PageId.Items,
        "view" or "viewsettings" => PageId.ViewSettings,
        "hud" => PageId.Hud,
        "main" => PageId.Main,
        "movement" => PageId.Movement,
        "inventory" => PageId.Inventory,
        "grenades" => PageId.Grenades,
        "configs" => PageId.Configs,
        _ => PageId.Aimbot
    };

    // ------------------------------------------------------------------ Deterministic direct starts

    private void ShowDirectLauncher(string[] args, string? capturePath)
    {
        var vm = new LauncherViewModel();
        if (args.Length > 0)
        {
            var progress = ParseDouble(ValueOf(args, "--progress"), 0);
            var stage = (ValueOf(args, "--stage") ?? "connecting").ToLowerInvariant() switch
            {
                "loading" => LauncherStage.Loading,
                "initializing" => LauncherStage.Initializing,
                "signingin" or "signin" => LauncherStage.SigningIn,
                _ => LauncherStage.Connecting
            };
            vm.SetStageForCapture(stage, progress);
        }

        var window = new LauncherWindow(vm);
        window.Show();
        if (!string.IsNullOrEmpty(capturePath))
        {
            ScheduleCapture(window, capturePath, 550);
        }
    }

    private void ShowDirectLoader(string[] args, string? capturePath)
    {
        var vm = new LoaderViewModel();
        var hasState = capturePath is not null || HasFlag(args, "--spoiler") || HasFlag(args, "--loading") ||
                       HasFlag(args, "--settings");
        if (hasState)
        {
            vm.SetStateForCapture(HasFlag(args, "--spoiler"), HasFlag(args, "--loading"), HasFlag(args, "--settings"));
        }

        var window = new LoaderWindow(vm);
        window.Show();
        if (!string.IsNullOrEmpty(capturePath))
        {
            ScheduleCapture(window, capturePath, 550);
        }
    }

    private void ShowDirectDialog(string? capturePath)
    {
        var dialog = new SuccessDialog();
        if (!string.IsNullOrEmpty(capturePath))
        {
            dialog.Loaded += (_, _) => ScheduleCapture(dialog, capturePath, 550);
        }

        dialog.Show();
    }

    // ------------------------------------------------------------------ Screenshot harness

    private static void ScheduleCapture(Window window, string path, int delayMs)
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(delayMs) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            try
            {
                Capture(window, path);
            }
            finally
            {
                Current.Shutdown();
            }
        };
        timer.Start();
    }

    private static void Capture(Window window, string path)
    {
        window.UpdateLayout();
        if (window.Content is not FrameworkElement root)
        {
            return;
        }

        var width = Math.Max(1, (int)Math.Ceiling(window.ActualWidth > 0 ? window.ActualWidth : window.Width));
        var height = Math.Max(1, (int)Math.Ceiling(window.ActualHeight > 0 ? window.ActualHeight : window.Height));
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(root);

        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(fullPath);
        encoder.Save(stream);
    }

    // ------------------------------------------------------------------ Argument helpers

    private static bool HasFlag(string[] args, string name) =>
        args.Any(a => string.Equals(a, name, StringComparison.OrdinalIgnoreCase));

    private static string? ValueOf(string[] args, string name)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }

        return null;
    }

    private static int ParseInt(string? value, int fallback) =>
        int.TryParse(value, out var result) ? result : fallback;

    private static double ParseDouble(string? value, double fallback) =>
        double.TryParse(value, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out var result)
            ? result
            : fallback;
}
