using System.Windows.Input;
using MidnightReplica.Core;

namespace MidnightReplica.Models;

/// <summary>Base class for rows rendered inside a settings card.</summary>
public abstract class SettingItem : ObservableObject
{
    protected SettingItem(string label)
    {
        Label = label;
        CycleColorCommand = new RelayCommand(CycleColor, () => SupportsColor);
        ToggleKeybindCommand = new RelayCommand(ToggleKeybind, () => SupportsKeybind);
    }

    public string Label { get; }

    public virtual bool SupportsColor => false;
    public virtual bool SupportsKeybind => false;

    public ICommand CycleColorCommand { get; }
    public ICommand ToggleKeybindCommand { get; }

    protected virtual void CycleColor()
    {
    }

    protected virtual void ToggleKeybind()
    {
    }
}
