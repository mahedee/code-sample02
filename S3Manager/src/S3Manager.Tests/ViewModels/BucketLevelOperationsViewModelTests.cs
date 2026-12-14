// Author: Mahedee Hasan

using S3Manager.Models;
using S3Manager.Services;
using S3Manager.ViewModels;
using Moq;
using Xunit;

namespace S3Manager.Tests.ViewModels;

public sealed class BucketLevelOperationsViewModelTests
{
    private readonly Mock<IS3Service>     _s3ServiceMock     = new();
    private readonly Mock<IDialogService> _dialogServiceMock = new();

    private BucketLevelOperationsViewModel CreateSut()
    {
        _s3ServiceMock
            .Setup(s => s.ListBucketsAsync(default))
            .ReturnsAsync(Enumerable.Empty<BucketInfo>());

        return new BucketLevelOperationsViewModel(_s3ServiceMock.Object, _dialogServiceMock.Object);
    }

    [Fact]
    public void Constructor_WithNullS3Service_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new BucketLevelOperationsViewModel(null!, _dialogServiceMock.Object));
    }

    [Fact]
    public void Constructor_WithNullDialogService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new BucketLevelOperationsViewModel(_s3ServiceMock.Object, null!));
    }

    [Fact]
    public void Constructor_WhenCreated_AllCommandsAreInitialised()
    {
        // Arrange & Act
        var sut = CreateSut();

        // Assert
        Assert.NotNull(sut.CreateBucketCommand);
        Assert.NotNull(sut.DeleteBucketCommand);
        Assert.NotNull(sut.BackCommand);
    }

    [Fact]
    public void CreateBucketCommand_WhenNewBucketNameIsEmpty_CannotExecute()
    {
        // Arrange
        var sut = CreateSut();
        sut.NewBucketName = string.Empty;

        // Act & Assert
        Assert.False(sut.CreateBucketCommand.CanExecute(null));
    }

    [Fact]
    public void CreateBucketCommand_WhenNewBucketNameIsWhitespace_CannotExecute()
    {
        // Arrange
        var sut = CreateSut();
        sut.NewBucketName = "   ";

        // Act & Assert
        Assert.False(sut.CreateBucketCommand.CanExecute(null));
    }

    [Fact]
    public void CreateBucketCommand_WhenNewBucketNameHasValue_CanExecute()
    {
        // Arrange
        var sut = CreateSut();
        sut.NewBucketName = "my-new-bucket";

        // Act & Assert
        Assert.True(sut.CreateBucketCommand.CanExecute(null));
    }

    [Fact]
    public void DeleteBucketCommand_WhenNoItemSelected_CannotExecute()
    {
        // Arrange
        var sut = CreateSut();
        sut.SelectedBucket = null;

        // Act & Assert
        Assert.False(sut.DeleteBucketCommand.CanExecute(null));
    }

    [Fact]
    public void DeleteBucketCommand_WhenBucketIsSelected_CanExecute()
    {
        // Arrange
        var sut = CreateSut();
        sut.SelectedBucket = new BucketInfo("test-bucket", DateTime.UtcNow);

        // Act & Assert
        Assert.True(sut.DeleteBucketCommand.CanExecute(null));
    }

    [Fact]
    public void BackCommand_WhenExecuted_RaisesRequestCloseEvent()
    {
        // Arrange
        var sut = CreateSut();
        var eventRaised = false;
        sut.RequestClose += (_, _) => eventRaised = true;

        // Act
        sut.BackCommand.Execute(null);

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void NewBucketName_WhenSet_RaisesPropertyChanged()
    {
        // Arrange
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.NewBucketName))
            {
                raised = true;
            }
        };

        // Act
        sut.NewBucketName = "bucket-name";

        // Assert
        Assert.True(raised);
    }

    [Fact]
    public void SelectedBucket_WhenSet_RaisesPropertyChanged()
    {
        // Arrange
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.SelectedBucket))
            {
                raised = true;
            }
        };

        // Act
        sut.SelectedBucket = new BucketInfo("test-bucket", DateTime.UtcNow);

        // Assert
        Assert.True(raised);
    }
}
