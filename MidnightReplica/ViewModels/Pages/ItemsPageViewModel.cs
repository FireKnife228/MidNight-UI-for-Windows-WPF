using System.Collections.ObjectModel;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

public sealed class ItemsPageViewModel : PageViewModelBase
{
    private readonly PreviewViewModel _itemsPreview = PreviewViewModel.Create(PreviewMode.Items);
    private readonly PreviewViewModel _projectilePreview = PreviewViewModel.Create(PreviewMode.Projectile);
    private PreviewViewModel? _preview;
    private ObservableCollection<CardViewModel> _rightCards;
    private ObservableCollection<CardViewModel> _leftCards;
    private bool _showsPreview = true;

    public ItemsPageViewModel()
    {
        _preview = _itemsPreview;
        _rightCards = new ObservableCollection<CardViewModel>();
        _leftCards = new ObservableCollection<CardViewModel>();
        AddTabs("ITEMS", "PROJECTILE", "C4 BOMB");
    }

    public ObservableCollection<CardViewModel> LeftCards
    {
        get => _leftCards;
        private set => SetProperty(ref _leftCards, value);
    }

    public override IEnumerable<PreviewViewModel> Previews
    {
        get
        {
            yield return _itemsPreview;
            yield return _projectilePreview;
        }
    }

    public ObservableCollection<CardViewModel> RightCards
    {
        get => _rightCards;
        private set => SetProperty(ref _rightCards, value);
    }

    public PreviewViewModel? Preview
    {
        get => _preview;
        private set => SetProperty(ref _preview, value);
    }

    public bool ShowsPreview
    {
        get => _showsPreview;
        private set => SetProperty(ref _showsPreview, value);
    }

    protected override void OnTabChanged()
    {
        if (Tabs.Count < 3)
        {
            return;
        }

        if (ReferenceEquals(SelectedTab, Tabs[0]))
        {
            BuildItems();
        }
        else if (ReferenceEquals(SelectedTab, Tabs[1]))
        {
            BuildProjectiles();
        }
        else
        {
            BuildBomb();
        }
    }

    private void BuildItems()
    {
        ShowsPreview = true;
        Preview = _itemsPreview;
        LeftCards = new ObservableCollection<CardViewModel>();
        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Main", Check("Enable")),
            new("Chams",
                Check("Visible", hasSwatch: true, swatchHex: "#2F8FFF"),
                Check("Invisible", hasSwatch: true, swatchHex: "#2F8FFF")),
            new("Glow",
                Check("Visible", hasSwatch: true),
                Check("Invisible", hasSwatch: true))
        };
    }

    private void BuildProjectiles()
    {
        ShowsPreview = true;
        Preview = _projectilePreview;
        LeftCards = new ObservableCollection<CardViewModel>();
        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Main",
                Check("Enable"),
                Check("Trajectory", hasGear: true),
                Check("Prediction", hasSwatch: true)),
            new("Glow",
                Check("HE Grenade", hasSwatch: true),
                Check("Flashbang", hasSwatch: true),
                Check("Smoke grenade", hasSwatch: true),
                Check("Molotov", hasSwatch: true),
                Check("Decoy", hasSwatch: true)),
            new("Chams",
                Check("HE Grenade", hasSwatch: true, swatchHex: "#FF2020"),
                Check("Flashbang", hasSwatch: true, swatchHex: "#00E5FF"),
                Check("Smoke Grenade", hasSwatch: true, swatchHex: "#00FF2A"),
                Check("Molotov", hasSwatch: true, swatchHex: "#F2EA00"),
                Check("Decoy", hasSwatch: true, swatchHex: "#8A8F94"))
        };
    }

    private void BuildBomb()
    {
        ShowsPreview = false;
        Preview = null;
        LeftCards = new ObservableCollection<CardViewModel>
        {
            new("Main",
                Check("Enable"),
                Drop("Damage indicator", "Bomb damage", "Bomb damage", "Bomb timer", "Bomb icon"))
        };
        RightCards = new ObservableCollection<CardViewModel>
        {
            new("Glow",
                Check("Visible", hasSwatch: true),
                Check("Invisible", hasSwatch: true)),
            new("Chams",
                Check("Visible", hasSwatch: true, swatchHex: "#2F8FFF"),
                Check("Invisible", hasSwatch: true, swatchHex: "#2F8FFF"))
        };
    }
}
