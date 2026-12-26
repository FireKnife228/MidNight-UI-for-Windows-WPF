using System.Collections.ObjectModel;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class PlayersPageViewModel : PageViewModelBase
{
    private readonly PreviewViewModel _enemyPreview = PreviewViewModel.Create(PreviewMode.Enemies);
    private readonly PreviewViewModel _teammatePreview = PreviewViewModel.Create(PreviewMode.Teammates);
    private PreviewViewModel _preview;
    private ObservableCollection<CardViewModel> _rightCards;

    public PlayersPageViewModel()
    {
        SetBuildScope("ENEMIES");
        EnemyCards = BuildEnemyCards();
        SetBuildScope("TEAMMATES");
        TeammateCards = BuildTeammateCards();
        _preview = _enemyPreview;
        _rightCards = EnemyCards;
        AddTabs("ENEMIES", "TEAMMATES");
    }

    public ObservableCollection<CardViewModel> EnemyCards { get; }
    public ObservableCollection<CardViewModel> TeammateCards { get; }

    public override IEnumerable<PreviewViewModel> Previews
    {
        get
        {
            yield return _enemyPreview;
            yield return _teammatePreview;
        }
    }

    public ObservableCollection<CardViewModel> RightCards
    {
        get => _rightCards;
        private set => SetProperty(ref _rightCards, value);
    }

    public PreviewViewModel Preview
    {
        get => _preview;
        private set => SetProperty(ref _preview, value);
    }

    protected override void OnTabChanged()
    {
        if (Tabs.Count < 2)
        {
            return;
        }

        var teammates = ReferenceEquals(SelectedTab, Tabs[1]);
        RightCards = teammates ? TeammateCards : EnemyCards;
        Preview = teammates ? _teammatePreview : _enemyPreview;
    }

    private ObservableCollection<CardViewModel> BuildEnemyCards() => new()
    {
        new CardViewModel("Globals",
            Check("Enable", hasKeybind: true),
            Check("Only visible"),
            Check("Skeleton", hasSwatch: true),
            Check("Offscreen", hasGear: true)),
        new CardViewModel("Sounds",
            Check("Sounds", hasGear: true),
            Single("Distance", 1128.0, 0, 2500, "0.0", 1.0),
            Check("Offscreen sounds", hasGear: true),
            Check("Chams", hasSwatch: true),
            Check("Glow", hasSwatch: true)),
        new CardViewModel("Chams",
            Check("Visible", hasSwatch: true, swatchHex: "#0AA5FF"),
            Check("Invisible", hasSwatch: true, swatchHex: "#5A49D6"),
            Drop("Type", "Glow", new[] { "Glow", "Solid", "Flat" }, hasGear: true)),
        new CardViewModel("Glow",
            Check("Visible", hasSwatch: true),
            Check("Invisible", hasSwatch: true))
    };

    private ObservableCollection<CardViewModel> BuildTeammateCards() => new()
    {
        new CardViewModel("Globals",
            Check("Enable", hasKeybind: true),
            Check("Only visible"),
            Check("Skeleton", hasSwatch: true),
            Check("Offscreen", hasGear: true)),
        new CardViewModel("Sounds",
            Check("Sounds", hasGear: true),
            Check("Offscreen sounds", hasGear: true),
            Single("Distance", 1128.0, 0, 2500, "0.0", 1.0, hasGear: true),
            Check("Chams", hasSwatch: true),
            Check("Glow", hasSwatch: true)),
        new CardViewModel("Chams",
            Check("Visible", hasSwatch: true, swatchHex: "#00E000"),
            Check("Invisible", hasSwatch: true, swatchHex: "#000000"),
            Drop("Type", "Solid", new[] { "Solid", "Glow", "Flat" }, hasGear: true)),
        new CardViewModel("Glow",
            Check("Visible", hasSwatch: true),
            Check("Invisible", hasSwatch: true))
    };
}
