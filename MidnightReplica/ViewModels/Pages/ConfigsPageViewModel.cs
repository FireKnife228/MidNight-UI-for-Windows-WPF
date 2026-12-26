using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using MidnightReplica.Core;
using MidnightReplica.Models;

namespace MidnightReplica.ViewModels.Pages;

/// <summary>
/// Configs page backed by real JSON files in the "config" folder: Create (custom name), Load, Save, Delete, Duplicate.
/// </summary>
public sealed class ConfigsPageViewModel : PageViewModelBase
{
    private readonly ConfigStore _store;
    private readonly SettingsManager _settings;
    private readonly ConfigDialogViewModel _dialog;
    private readonly List<ConfigItem> _all = new();
    private string _sortOption = "Newest";
    private string? _activeFilePath;

    public ConfigsPageViewModel(ConfigStore store, SettingsManager settings, ConfigDialogViewModel dialog)
    {
        _store = store;
        _settings = settings;
        _dialog = dialog;
        CreateCommand = new RelayCommand(BeginCreate);
        ReloadCommand = new RelayCommand(ReloadFromDisk);
        LoadCommand = new RelayCommand(LoadConfig);
        SaveCommand = new RelayCommand(SaveConfig);
        DuplicateCommand = new RelayCommand(DuplicateConfig);
        DeleteCommand = new RelayCommand(DeleteConfig);
        ReloadFromDisk();
    }

    public ObservableCollection<ConfigItem> Configs { get; } = new();
    public IReadOnlyList<string> SortOptions { get; } = new[] { "Newest", "Oldest", "Name" };
    public bool IsEmpty => Configs.Count == 0;

    public string SortOption
    {
        get => _sortOption;
        set
        {
            if (SetProperty(ref _sortOption, value))
            {
                ApplySort();
            }
        }
    }

    public ICommand CreateCommand { get; }
    public ICommand ReloadCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DuplicateCommand { get; }
    public ICommand DeleteCommand { get; }

    private void ReloadFromDisk()
    {
        _all.Clear();
        foreach (var info in _store.List())
        {
            _all.Add(new ConfigItem(info.Name, info.Modified, info.FilePath, info.SavedUtc, IsActivePath(info.FilePath)));
        }

        ApplySort();
    }

    private bool IsActivePath(string path) =>
        _activeFilePath is not null && string.Equals(_activeFilePath, path, StringComparison.OrdinalIgnoreCase);

    /// <summary>Opens the "Save config" name dialog (also used by the --config-dialog capture flag).</summary>
    public void OpenCreateDialog() => BeginCreate();

    private void BeginCreate()
    {
        _dialog.OpenInput(
            "Save config",
            "Enter a name for the new config. The current settings will be saved to the config folder.",
            "My config",
            "Save",
            name =>
            {
                var error = _store.ValidateName(name);
                if (error is not null)
                {
                    return error;
                }

                try
                {
                    var path = _store.SaveNew(name, _settings.Capture());
                    _activeFilePath = path;
                    ReloadFromDisk();
                    return null;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
                {
                    return "Could not save the config: " + ex.Message;
                }
            });
    }

    private void LoadConfig(object? parameter)
    {
        if (parameter is not ConfigItem item)
        {
            return;
        }

        try
        {
            var snapshot = _store.Load(item.FilePath);
            if (snapshot is null)
            {
                ReloadFromDisk();
                return;
            }

            _settings.Apply(snapshot);
            _activeFilePath = item.FilePath;
            foreach (var config in _all)
            {
                config.IsActive = IsActivePath(config.FilePath);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            ShowError("Load failed", "Could not load the config: " + ex.Message);
        }
    }

    private void SaveConfig(object? parameter)
    {
        if (parameter is not ConfigItem item)
        {
            return;
        }

        try
        {
            var snapshot = _settings.Capture();
            snapshot.Name = item.Name;
            _store.Overwrite(item.FilePath, snapshot);
            _activeFilePath = item.FilePath;
            ReloadFromDisk();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            ShowError("Save failed", "Could not save the config: " + ex.Message);
        }
    }

    private void DeleteConfig(object? parameter)
    {
        if (parameter is not ConfigItem item)
        {
            return;
        }

        _dialog.OpenMessage(
            "Delete config",
            $"Delete \"{item.Name}\"? This cannot be undone.",
            "Delete",
            () =>
            {
                try
                {
                    _store.Delete(item.FilePath);
                    if (IsActivePath(item.FilePath))
                    {
                        _activeFilePath = null;
                    }

                    ReloadFromDisk();
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
                {
                    ShowError("Delete failed", "Could not delete the config: " + ex.Message);
                }
            });
    }

    private void DuplicateConfig(object? parameter)
    {
        if (parameter is not ConfigItem source)
        {
            return;
        }

        try
        {
            var snapshot = _store.Load(source.FilePath);
            if (snapshot is null)
            {
                ReloadFromDisk();
                return;
            }

            var baseName = source.Name + " copy";
            var name = baseName;
            var index = 2;
            while (_store.NameExists(name))
            {
                name = $"{baseName} {index++}";
            }

            _store.SaveNew(name, snapshot);
            ReloadFromDisk();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or InvalidOperationException)
        {
            ShowError("Duplicate failed", "Could not duplicate the config: " + ex.Message);
        }
    }

    private void ShowError(string title, string message) =>
        _dialog.OpenMessage(title, message, "OK", () => { });

    private void ApplySort()
    {
        var list = SortOption switch
        {
            "Name" => _all.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            "Oldest" => _all.OrderBy(c => c.SavedUtc).ToList(),
            _ => _all.OrderByDescending(c => c.SavedUtc).ToList()
        };

        Configs.Clear();
        foreach (var item in list)
        {
            Configs.Add(item);
        }

        OnPropertyChanged(nameof(IsEmpty));
    }
}
