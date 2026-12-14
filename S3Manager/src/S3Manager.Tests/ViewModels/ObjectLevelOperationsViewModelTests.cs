// Author: Mahedee Hasan

using S3Manager.Models;
using S3Manager.Services;
using S3Manager.ViewModels;
using Moq;
using Xunit;

namespace S3Manager.Tests.ViewModels;

public sealed class ObjectLevelOperationsViewModelTests
{
    private readonly Mock<IS3Service>         _s3Mock             = new();
    private readonly Mock<IDialogService>     _dialogMock         = new();
    private readonly Mock<IFileDialogService> _fileDialogMock     = new();

    private static readonly BucketInfo[] _buckets =
    [
        new("bucket-a", DateTime.UtcNow),
        new("bucket-b", DateTime.UtcNow)
    ];

    private static readonly ObjectInfo[] _objects =
    [
        new("file1.txt", 1024),
        new("file2.jpg", 2048)
    ];

    private ObjectLevelOperationsViewModel CreateSut()
    {
        _s3Mock
            .Setup(s => s.ListBucketsAsync(default))
            .ReturnsAsync(_buckets);

        return new ObjectLevelOperationsViewModel(
            _s3Mock.Object,
            _dialogMock.Object,
            _fileDialogMock.Object);
    }

    // ── Constructor guard tests ──────────────────────────────────────

    [Fact]
    public void Constructor_WithNullS3Service_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ObjectLevelOperationsViewModel(null!, _dialogMock.Object, _fileDialogMock.Object));
    }

    [Fact]
    public void Constructor_WithNullDialogService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ObjectLevelOperationsViewModel(_s3Mock.Object, null!, _fileDialogMock.Object));
    }

    [Fact]
    public void Constructor_WithNullFileDialogService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ObjectLevelOperationsViewModel(_s3Mock.Object, _dialogMock.Object, null!));
    }

    // ── Command initialisation ───────────────────────────────────────

    [Fact]
    public void Constructor_WhenCreated_AllCommandsAreInitialised()
    {
        var sut = CreateSut();

        Assert.NotNull(sut.BrowseCommand);
        Assert.NotNull(sut.UploadCommand);
        Assert.NotNull(sut.DownloadCommand);
        Assert.NotNull(sut.DeleteCommand);
        Assert.NotNull(sut.BackCommand);
    }

    // ── Command CanExecute tests ─────────────────────────────────────

    [Fact]
    public void UploadCommand_WithNoBucketAndNoFilePath_CannotExecute()
    {
        var sut = CreateSut();

        Assert.False(sut.UploadCommand.CanExecute(null));
    }

    [Fact]
    public void DownloadCommand_WithNoSelectedObject_CannotExecute()
    {
        var sut = CreateSut();

        Assert.False(sut.DownloadCommand.CanExecute(null));
    }

    [Fact]
    public void DeleteCommand_WithNoSelectedObject_CannotExecute()
    {
        var sut = CreateSut();

        Assert.False(sut.DeleteCommand.CanExecute(null));
    }

    // ── BackCommand ──────────────────────────────────────────────────

    [Fact]
    public void BackCommand_WhenExecuted_RaisesRequestClose()
    {
        var sut = CreateSut();
        var raised = false;
        sut.RequestClose += (_, _) => raised = true;

        sut.BackCommand.Execute(null);

        Assert.True(raised);
    }

    // ── PropertyChanged ──────────────────────────────────────────────

    [Fact]
    public void SelectedBucket_WhenChanged_RaisesPropertyChanged()
    {
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.SelectedBucket))
            {
                raised = true;
            }
        };

        _s3Mock
            .Setup(s => s.ListObjectsAsync("bucket-a", default))
            .ReturnsAsync([]);

        sut.SelectedBucket = "bucket-a";

        Assert.True(raised);
    }

    [Fact]
    public void LocalFilePath_WhenChanged_RaisesPropertyChanged()
    {
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.LocalFilePath))
            {
                raised = true;
            }
        };

        sut.LocalFilePath = "C:\\test.txt";

        Assert.True(raised);
    }

    // ── LoadObjectsAsync ─────────────────────────────────────────────

    [Fact]
    public async Task LoadObjectsAsync_WhenBucketSelected_PopulatesObjects()
    {
        var sut = CreateSut();
        _s3Mock
            .Setup(s => s.ListObjectsAsync("bucket-a", default))
            .ReturnsAsync(_objects);

        sut.SelectedBucket = "bucket-a";
        await Task.Delay(100); // allow fire-and-forget to complete

        Assert.Equal(2, sut.Objects.Count);
    }

    // ── LoadBucketsAsync ─────────────────────────────────────────────

    [Fact]
    public async Task LoadBucketsAsync_WhenCalled_PopulatesBuckets()
    {
        var sut = CreateSut();
        await sut.LoadBucketsAsync();

        Assert.Equal(2, sut.Buckets.Count);
    }
}
