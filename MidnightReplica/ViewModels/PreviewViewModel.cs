using System.Collections.ObjectModel;
using System.Windows.Media;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels;

/// <summary>
/// State of one ESP preview: base image, feature palette (chips) and which features are drawn.
/// </summary>
public sealed class PreviewViewModel : ObservableObject
{
    private PreviewViewModel(PreviewMode mode, ImageSource image, IEnumerable<(string Id, string Label, bool Active)> features)
    {
        Mode = mode;
        Image = image;
        foreach (var (id, label, active) in features)
        {
            var feature = new PreviewFeature(id, label, active);
            feature.PropertyChanged += (_, _) => OnFeatureChanged(feature);
            Features.Add(feature);
        }
    }

    public PreviewMode Mode { get; }
    public ImageSource Image { get; }
    public ObservableCollection<PreviewFeature> Features { get; } = new();

    /// <summary>Raised whenever any feature is toggled so the drawing surface can repaint.</summary>
    public event Action? Changed;

    public IReadOnlyList<string> ActiveIds =>
        Features.Where(f => f.IsActive).Select(f => f.Id).ToList();

    public static PreviewViewModel Create(PreviewMode mode)
    {
        var (imageKey, features) = mode switch
        {
            PreviewMode.Teammates => ("esp_teammates.png", new[]
            {
                ("box", "Box", false), ("health", "Health", false), ("ammo", "Ammo", false),
                ("name", "Name", false), ("flags", "Flags", false), ("weapon", "Weapon", false),
                ("skeleton", "Bones", false), ("snap", "Snap", false), ("glow", "Glow", false)
            }),
            PreviewMode.Items => ("esp_items.png", new[]
            {
                ("icon", "Icon", false), ("box", "Box", false), ("name", "Name", false),
                ("distance", "Distance", false), ("ammo", "Ammo bar", false), ("price", "Price", false),
                ("glow", "Glow", false)
            }),
            PreviewMode.Projectile => ("esp_projectile.png", new[]
            {
                ("name", "Name", false), ("box", "Box", false), ("distance", "Distance", false),
                ("icon", "Icon", false), ("timer", "Timer", false), ("traj", "Trajectory", false),
                ("glow", "Glow", false)
            }),
            _ => ("esp_enemies.png", new[]
            {
                ("name", "Name", false), ("health", "Health", false), ("flags", "Flags", false),
                ("ammo", "Ammo", false), ("weapon", "Weapon", false),
                ("box", "Box", false), ("skeleton", "Skeleton", false), ("snap", "Snap", false),
                ("glow", "Glow", false)
            })
        };

        return new PreviewViewModel(mode, AssetLoader.Image(imageKey), features);
    }

    public PreviewFeature? Find(string? id) =>
        id is null ? null : Features.FirstOrDefault(f => f.Id == id);

    public bool Activate(string? id)
    {
        var feature = Find(id);
        if (feature is null || feature.IsActive)
        {
            return false;
        }

        feature.IsActive = true;
        return true;
    }

    public bool Deactivate(string? id)
    {
        var feature = Find(id);
        if (feature is null || !feature.IsActive)
        {
            return false;
        }

        feature.IsActive = false;
        return true;
    }

    public bool Toggle(string? id)
    {
        var feature = Find(id);
        if (feature is null)
        {
            return false;
        }

        feature.IsActive = !feature.IsActive;
        return true;
    }

    public void SetActive(IEnumerable<string> ids)
    {
        var wanted = new HashSet<string>(ids, StringComparer.Ordinal);
        foreach (var feature in Features)
        {
            feature.IsActive = wanted.Contains(feature.Id);
        }
    }

    /// <summary>Maps a dragged settings row label (for example "Skeleton", "Chams", "Trajectory") to a preview feature.</summary>
    public bool CanActivateByLabel(string? label) => ResolveLabel(label) is not null;

    public bool ActivateByLabel(string? label)
    {
        var id = ResolveLabel(label);
        return id is not null && Activate(id);
    }

    private string? ResolveLabel(string? label)
    {
        var key = label?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(key))
        {
            return null;
        }

        var id = Mode switch
        {
            PreviewMode.Enemies or PreviewMode.Teammates => key switch
            {
                "skeleton" or "bones" => "skeleton",
                "box" => "box",
                "snap" or "snapline" or "snap line" => "snap",
                "glow" or "chams" or "visible" or "invisible" => "glow",
                "name" => "name",
                "flags" or "money" => "flags",
                "health" => "health",
                "ammo" or "ammo bar" => "ammo",
                "weapon" or "weapon name" => "weapon",
                _ => null
            },
            PreviewMode.Items => key switch
            {
                "glow" or "chams" or "visible" or "invisible" => "glow",
                "box" => "box",
                "name" or "weapon name" => "name",
                "distance" => "distance",
                "ammo" or "ammo bar" => "ammo",
                "money" or "price" => "price",
                "icon" => "icon",
                _ => null
            },
            PreviewMode.Projectile => key switch
            {
                "trajectory" or "prediction" or "traj" => "traj",
                "glow" or "chams" or "visible" or "invisible" => "glow",
                "timer" => "timer",
                "box" => "box",
                "name" or "weapon name" => "name",
                "distance" => "distance",
                "icon" => "icon",
                _ => null
            },
            _ => null
        };

        return id is not null && Features.Any(f => f.Id == id) ? id : null;
    }

    private void OnFeatureChanged(PreviewFeature feature)
    {
        Changed?.Invoke();
    }
}
