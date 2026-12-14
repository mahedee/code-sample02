// Author: Mahedee Hasan

using S3Manager.Helpers;
using S3Manager.Models;
using S3Manager.Services;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace S3Manager.ViewModels;

/// <summary>ViewModel for the Bucket Level Operations window.</summary>
public sealed partial class BucketLevelOperationsViewModel : BaseViewModel
{
    private readonly IS3Service _s3Service;
    private readonly IDialogService _dialogService;

    private string _newBucketName = string.Empty;
    private BucketInfo? _selectedBucket;
    private bool _isBusy;

    public string NewBucketName
    {
        get => _newBucketName;
        set => SetProperty(ref _newBucketName, value);
    }

    public BucketInfo? SelectedBucket
    {
        get => _selectedBucket;
        set => SetProperty(ref _selectedBucket, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetProperty(ref _isBusy, value);
    }

    public ObservableCollection<BucketInfo> Buckets { get; } = [];

    /// <summary>Raised when the window should close (e.g., Back button).</summary>
    public event EventHandler? RequestClose;

    public ICommand CreateBucketCommand { get; }
    public ICommand DeleteBucketCommand { get; }
    public ICommand BackCommand { get; }

    public BucketLevelOperationsViewModel(IS3Service s3Service, IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(s3Service);
        ArgumentNullException.ThrowIfNull(dialogService);
        _s3Service = s3Service;
        _dialogService = dialogService;

        CreateBucketCommand = new AsyncRelayCommand(
            CreateBucketAsync,
            () => !IsBusy && !string.IsNullOrWhiteSpace(NewBucketName));

        DeleteBucketCommand = new AsyncRelayCommand(
            DeleteBucketAsync,
            () => !IsBusy && SelectedBucket is not null);

        BackCommand = new RelayCommand(() => RequestClose?.Invoke(this, EventArgs.Empty));

        _ = LoadBucketsAsync();
    }

    public async Task LoadBucketsAsync()
    {
        IsBusy = true;
        try
        {
            var buckets = await _s3Service.ListBucketsAsync();
            Buckets.Clear();
            foreach (var bucket in buckets)
            {
                Buckets.Add(bucket);
            }
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load buckets: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CreateBucketAsync()
    {
        var name = NewBucketName.Trim();
        if (!BucketNameRegex().IsMatch(name))
        {
            _dialogService.ShowError(
                "Bucket names must be 3-63 characters and use only lowercase letters, numbers, dots and hyphens, " +
                "starting and ending with a letter or number.");
            return;
        }

        IsBusy = true;
        try
        {
            await _s3Service.CreateBucketAsync(name);
            NewBucketName = string.Empty;
            await LoadBucketsAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to create bucket '{name}': {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9.-]{1,61}[a-z0-9]$")]
    private static partial Regex BucketNameRegex();

    private async Task DeleteBucketAsync()
    {
        if (SelectedBucket is null)
        {
            return;
        }

        if (!_dialogService.Confirm($"Delete bucket '{SelectedBucket.Name}'? This action cannot be undone.", "Delete Bucket"))
        {
            return;
        }

        var name = SelectedBucket.Name;
        IsBusy = true;
        try
        {
            await _s3Service.DeleteBucketAsync(name);
            await LoadBucketsAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to delete bucket '{name}': {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
