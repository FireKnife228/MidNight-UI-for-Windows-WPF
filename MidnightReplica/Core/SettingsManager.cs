using System.Globalization;
using MidnightReplica.Models;
using MidnightReplica.ViewModels.Pages;

namespace MidnightReplica.Core;

/// <summary>Captures the whole overlay state into a snapshot and applies a loaded snapshot back to every page.</summary>
public sealed class SettingsManager
{
    private readonly IReadOnlyDictionary<PageId, PageViewModelBase> _pages;
    private readonly OverlaySettings _overlay;

    public SettingsManager(IReadOnlyDictionary<PageId, PageViewModelBase> pages, OverlaySettings overlay)
    {
        _pages = pages;
        _overlay = overlay;
    }

    public ConfigSnapshot Capture()
    {
        var snapshot = new ConfigSnapshot
        {
            SavedAt = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)
        };

        foreach (var page in _pages.Values)
        {
            foreach (var pair in page.ExportState())
            {
                snapshot.Options[pair.Key] = pair.Value;
            }

            foreach (var preview in page.Previews)
            {
                snapshot.Previews[preview.Mode.ToString()] = preview.ActiveIds.ToList();
            }
        }

        if (_pages.TryGetValue(PageId.Aimbot, out var pageVm) && pageVm is AimbotPageViewModel aimbot)
        {
            snapshot.WeaponCategory = aimbot.SelectedCategory?.Title;
            snapshot.SelectedWeapons = aimbot.WeaponCategories
                .SelectMany(c => c.Weapons)
                .Where(w => w.IsSelected)
                .Select(w => w.Name)
                .ToList();
        }

        snapshot.Overlay = new OverlaySettingsState
        {
            Language = _overlay.Language,
            EspDpiScale = _overlay.EspDpiScale,
            DpiScale = _overlay.DpiScale,
            MenuKey = _overlay.MenuKey,
            VisualsKey = _overlay.VisualsKey,
            InputKey = _overlay.InputKey
        };

        return snapshot;
    }

    public void Apply(ConfigSnapshot snapshot)
    {
        var options = snapshot.Options ?? new Dictionary<string, OptionState>();
        foreach (var page in _pages.Values)
        {
            page.ImportState(options);

            foreach (var preview in page.Previews)
            {
                if (snapshot.Previews is not null &&
                    snapshot.Previews.TryGetValue(preview.Mode.ToString(), out var active))
                {
                    preview.SetActive(active ?? new List<string>());
                }
            }
        }

        if (_pages.TryGetValue(PageId.Aimbot, out var pageVm) && pageVm is AimbotPageViewModel aimbot)
        {
            var selected = new HashSet<string>(snapshot.SelectedWeapons ?? new List<string>(), StringComparer.Ordinal);
            foreach (var category in aimbot.WeaponCategories)
            {
                foreach (var weapon in category.Weapons)
                {
                    weapon.IsSelected = selected.Contains(weapon.Name);
                }
            }

            var target = aimbot.WeaponCategories.FirstOrDefault(c => c.Title == snapshot.WeaponCategory);
            if (target is not null)
            {
                aimbot.SelectedCategory = target;
            }
        }

        if (snapshot.Overlay is { } overlay)
        {
            if (_overlay.Languages.Contains(overlay.Language))
            {
                _overlay.Language = overlay.Language;
            }

            if (_overlay.Scales.Contains(overlay.EspDpiScale))
            {
                _overlay.EspDpiScale = overlay.EspDpiScale;
            }

            if (_overlay.Scales.Contains(overlay.DpiScale))
            {
                _overlay.DpiScale = overlay.DpiScale;
            }

            if (!string.IsNullOrEmpty(overlay.MenuKey))
            {
                _overlay.MenuKey = overlay.MenuKey;
            }

            if (!string.IsNullOrEmpty(overlay.VisualsKey))
            {
                _overlay.VisualsKey = overlay.VisualsKey;
            }

            if (!string.IsNullOrEmpty(overlay.InputKey))
            {
                _overlay.InputKey = overlay.InputKey;
            }
        }
    }
}
