using System.Windows.Input;
using MidnightReplica.Core;

namespace MidnightReplica.ViewModels;

/// <summary>State of the modal dialog used by the Configs page for names, confirmations and error messages.</summary>
public sealed class ConfigDialogViewModel : ObservableObject
{
    private Func<string, string?>? _onConfirm;
    private Action? _onAccept;
    private bool _isOpen;
    private bool _isInput;
    private string _title = string.Empty;
    private string _hint = string.Empty;
    private string _inputText = string.Empty;
    private string _confirmText = "Save";
    private string _error = string.Empty;

    public ConfigDialogViewModel()
    {
        ConfirmCommand = new RelayCommand(Confirm);
        CancelCommand = new RelayCommand(Cancel);
    }

    public bool IsOpen
    {
        get => _isOpen;
        private set => SetProperty(ref _isOpen, value);
    }

    public bool IsInput
    {
        get => _isInput;
        private set => SetProperty(ref _isInput, value);
    }

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public string Hint
    {
        get => _hint;
        private set => SetProperty(ref _hint, value);
    }

    public string InputText
    {
        get => _inputText;
        set
        {
            if (SetProperty(ref _inputText, value) && _error.Length > 0)
            {
                Error = string.Empty;
            }
        }
    }

    public string ConfirmText
    {
        get => _confirmText;
        private set => SetProperty(ref _confirmText, value);
    }

    public string Error
    {
        get => _error;
        private set => SetProperty(ref _error, value);
    }

    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    /// <summary>Opens a name prompt. <paramref name="onConfirm"/> returns an error message to keep the dialog open, or null on success.</summary>
    public void OpenInput(string title, string hint, string initial, string confirmText, Func<string, string?> onConfirm)
    {
        _onAccept = null;
        _onConfirm = onConfirm;
        Title = title;
        Hint = hint;
        _inputText = initial;
        OnPropertyChanged(nameof(InputText));
        ConfirmText = confirmText;
        Error = string.Empty;
        IsInput = true;
        IsOpen = true;
    }

    /// <summary>Opens a confirmation / message dialog with a single confirm button and Cancel.</summary>
    public void OpenMessage(string title, string message, string confirmText, Action onAccept)
    {
        _onConfirm = null;
        _onAccept = onAccept;
        Title = title;
        Hint = message;
        _inputText = string.Empty;
        OnPropertyChanged(nameof(InputText));
        ConfirmText = confirmText;
        Error = string.Empty;
        IsInput = false;
        IsOpen = true;
    }

    public void Close()
    {
        _onConfirm = null;
        _onAccept = null;
        IsOpen = false;
        Error = string.Empty;
    }

    private void Confirm()
    {
        if (!IsOpen)
        {
            return;
        }

        if (_onConfirm is not null)
        {
            var error = _onConfirm(InputText);
            if (!string.IsNullOrEmpty(error))
            {
                Error = error;
                return;
            }

            Close();
            return;
        }

        var accept = _onAccept;
        Close();
        accept?.Invoke();
    }

    private void Cancel() => Close();
}
