// Author: Mahedee Hasan

using S3Manager.Helpers;
using S3Manager.Models;
using S3Manager.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace S3Manager.ViewModels;

/// <summary>ViewModel for the Object Level Operations window.</summary>
public sealed class ObjectLevelOperationsViewModel : BaseViewModel
{
    private readonly IS3Service _s3Service;
    private readonly IDialogService _dialogService;
    private readonly IFileDialogService _fileDialogService;

    private string? _selectedBucket;
    private string _localFilePath = string.Empty;
    private ObjectInfo? _selectedObject;
    private bool _isBusy;

    public string? SelectedBucket
    {
        get => _selectedBucket;
        set
        {
            if (SetProperty(ref _selectedBucket, value) && value is not null)
            {
                _ = LoadObjectsAsync();
            }
        }
    }

    public string LocalFilePath
    {
        get => _localFilePath;
        set => SetProperty(ref _localFilePath, value);
    }

    public ObjectInfo? SelectedObject
    {
        get => _selectedObject;
        set => SetProperty(ref _selectedObject, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetProperty(ref _isBusy, value);
    }

    public ObservableCollection<string>     Buckets { get; } = [];
    public ObservableCollection<ObjectInfo> Objects { get; } = [];

    /// <summary>Raised when the window should close.</summary>
    public event EventHandler? RequestClose;

    public ICommand BrowseCommand    { get; }
    public ICommand UploadCommand    { get; }
    public ICommand DownloadCommand  { get; }
    public ICommand DeleteCommand    { get; }
    public ICommand BackCommand      { get; }

    public ObjectLevelOperationsViewModel(
        IS3Service s3Service,
        IDialogService dialogService,
        IFileDialogService fileDialogService)
    {
        ArgumentNullException.ThrowIfNull(s3Service);
        ArgumentNullException.ThrowIfNull(dialogService);
        ArgumentNullException.ThrowIfNull(fileDialogService);

        _s3Service         = s3Service;
        _dialogService     = dialogService;
        _fileDialogService = fileDialogService;

        BrowseCommand   = new RelayCommand(ExecuteBrowse);
        UploadCommand   = new AsyncRelayCommand(UploadAsync,   () => !IsBusy && SelectedBucket is not null && !string.IsNullOrWhiteSpace(LocalFilePath));
        DownloadCommand = new AsyncRelayCommand(DownloadAsync, () => !IsBusy && SelectedObject is not null);
        DeleteCommand   = new AsyncRelayCommand(DeleteAsync,   () => !IsBusy && SelectedObject is not null);
        BackCommand     = new RelayCommand(() => RequestClose?.Invoke(this, EventArgs.Empty));

        _ = LoadBucketsAsync();
    }

    public async Task LoadBucketsAsync()
    {
        IsBusy = true;
        try
        {
            var buckets = await _s3Service.ListBucketsAsync();
            Buckets.Clear();
            foreach (var b in buckets)
            {
                Buckets.Add(b.Name);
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

    public async Task LoadObjectsAsync()
    {
        if (SelectedBucket is null)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var objects = await _s3Service.ListObjectsAsync(SelectedBucket);
            Objects.Clear();
            foreach (var obj in objects)
            {
                Objects.Add(obj);
            }
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load objects: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ExecuteBrowse()
    {
        var path = _fileDialogService.BrowseForFile("Select file to upload");
        if (path is not null)
        {
            LocalFilePath = path;
        }
    }

    private async Task UploadAsync()
    {
        if (SelectedBucket is null || string.IsNullOrWhiteSpace(LocalFilePath))
        {
            return;
        }

        IsBusy = true;
        try
        {
            await _s3Service.UploadObjectAsync(SelectedBucket, LocalFilePath);
            LocalFilePath = string.Empty;
            await LoadObjectsAsync();
            _dialogService.ShowInfo("File uploaded successfully.", "Upload");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Upload failed: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DownloadAsync()
    {
        if (SelectedObject is null || SelectedBucket is null)
        {
            return;
        }

        var savePath = _fileDialogService.BrowseForSaveLocation(SelectedObject.Key);
        if (savePath is null)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await _s3Service.DownloadObjectAsync(SelectedBucket, SelectedObject.Key, savePath);
            _dialogService.ShowInfo($"'{SelectedObject.Key}' downloaded successfully.", "Download");
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Download failed: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedObject is null || SelectedBucket is null)
        {
            return;
        }

        if (!_dialogService.Confirm($"Delete '{SelectedObject.Key}' from '{SelectedBucket}'?", "Delete Object"))
        {
            return;
        }

        var key = SelectedObject.Key;
        IsBusy = true;
        try
        {
            await _s3Service.DeleteObjectAsync(SelectedBucket, key);
            await LoadObjectsAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Delete failed: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
