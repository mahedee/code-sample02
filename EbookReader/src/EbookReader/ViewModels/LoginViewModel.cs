// Author: Mahedee Hasan

using EbookReader.Helpers;
using EbookReader.Models;
using EbookReader.Services;
using System.Windows.Input;

namespace EbookReader.ViewModels;

/// <summary>
/// ViewModel for the Login window.
/// Validates credentials against DynamoDB and opens the Bookshelf on success.
/// </summary>
public sealed class LoginViewModel : BaseViewModel
{
    private readonly IDynamoDbService _dynamoService;
    private readonly IWindowService _windowService;
    private readonly IDialogService _dialogService;

    private string _username      = string.Empty;
    private string _password      = string.Empty;
    private string _errorMessage  = string.Empty;
    private bool   _isLoading;

    public string Username
    {
        get => _username;
        set
        {
            SetProperty(ref _username, value);
            OnPropertyChanged(nameof(CanLogin));
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            SetProperty(ref _password, value);
            OnPropertyChanged(nameof(CanLogin));
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool CanLogin
        => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    public ICommand LoginCommand { get; }

    /// <summary>Raised when the login window should be closed (after successful login).</summary>
    public event EventHandler? RequestClose;

    public LoginViewModel(IDynamoDbService dynamoService, IWindowService windowService,
                          IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(dynamoService);
        ArgumentNullException.ThrowIfNull(windowService);
        ArgumentNullException.ThrowIfNull(dialogService);

        _dynamoService = dynamoService;
        _windowService = windowService;
        _dialogService = dialogService;

        LoginCommand = new AsyncRelayCommand(LoginAsync, () => CanLogin && !IsLoading);
    }

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        IsLoading    = true;

        try
        {
            var isValid = await _dynamoService.ValidateLoginAsync(Username, Password)
                                              .ConfigureAwait(true);  // resume on UI thread

            if (!isValid)
            {
                ErrorMessage = "Invalid username or password.";
                return;
            }

            var session = new UserSession { Username = Username };
            _windowService.ShowBookshelf(session);
            RequestClose?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Login failed: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
