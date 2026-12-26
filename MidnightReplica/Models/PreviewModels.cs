using MidnightReplica.Core;

namespace MidnightReplica.Models;

/// <summary>Which base picture and feature catalog an ESP preview uses.</summary>
public enum PreviewMode
{
    Enemies,
    Teammates,
    Items,
    Projectile
}

/// <summary>A draggable ESP preview element shown as a chip under the preview.</summary>
public sealed class PreviewFeature : ObservableObject
{
    private bool _isActive;

    public PreviewFeature(string id, string label, bool isActive)
    {
        Id = id;
        Label = label;
        _isActive = isActive;
    }

    public string Id { get; }
    public string Label { get; }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }
}
