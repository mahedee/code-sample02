// Author: Mahedee Hasan

using S3Manager.Helpers;
using S3Manager.Services;
using System.Windows;
using System.Windows.Input;

namespace S3Manager.ViewModels;

/// <summary>
/// ViewModel for the main application window.
/// </summary>
public sealed class MainViewModel : BaseViewModel
{
    private readonly IDialogService _dialogService;
    private readonly IWindowService _windowService;

    private string _title = "S3Manager";
    private string _statusMessage = "Khaleda Islam @Centennial College.";

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand BucketLevelOperationsCommand { get; }
    public ICommand ObjectLevelOperationsCommand { get; }
    public ICommand ExitCommand { get; }

    public MainViewModel(IDialogService dialogService, IWindowService windowService)
    {
        ArgumentNullException.ThrowIfNull(dialogService);
        ArgumentNullException.ThrowIfNull(windowService);
        _dialogService = dialogService;
        _windowService = windowService;

        BucketLevelOperationsCommand = new RelayCommand(ExecuteBucketLevelOperations);
        ObjectLevelOperationsCommand = new RelayCommand(ExecuteObjectLevelOperations);
        ExitCommand                  = new RelayCommand(ExecuteExit);
    }

    private void ExecuteBucketLevelOperations()
        => _windowService.ShowBucketLevelOperations();

    private void ExecuteObjectLevelOperations()
        => _windowService.ShowObjectLevelOperations();

    private static void ExecuteExit()
        => Application.Current.Shutdown();
}
