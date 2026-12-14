// Author: Mahedee Hasan

using S3Manager.Services;
using S3Manager.ViewModels;
using Moq;
using Xunit;

namespace S3Manager.Tests.ViewModels;

public sealed class MainViewModelTests
{
    private readonly Mock<IDialogService> _dialogServiceMock = new();
    private readonly Mock<IWindowService> _windowServiceMock = new();

    private MainViewModel CreateSut() => new(_dialogServiceMock.Object, _windowServiceMock.Object);

    [Fact]
    public void Constructor_WhenCreated_TitleIsLabHash1()
    {
        // Arrange & Act
        var sut = CreateSut();

        // Assert
        Assert.Equal("S3Manager", sut.Title);
    }

    [Fact]
    public void Constructor_WhenCreated_StatusMessageContainsAuthorName()
    {
        // Arrange & Act
        var sut = CreateSut();

        // Assert
        Assert.Contains("Khaleda Islam", sut.StatusMessage);
    }

    [Fact]
    public void Constructor_WithNullDialogService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new MainViewModel(null!, _windowServiceMock.Object));
    }

    [Fact]
    public void Constructor_WithNullWindowService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new MainViewModel(_dialogServiceMock.Object, null!));
    }

    [Fact]
    public void Constructor_WhenCreated_AllCommandsAreInitialised()
    {
        // Arrange & Act
        var sut = CreateSut();

        // Assert
        Assert.NotNull(sut.BucketLevelOperationsCommand);
        Assert.NotNull(sut.ObjectLevelOperationsCommand);
        Assert.NotNull(sut.ExitCommand);
    }

    [Fact]
    public void BucketLevelOperationsCommand_WhenExecuted_CallsShowBucketLevelOperations()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.BucketLevelOperationsCommand.Execute(null);

        // Assert
        _windowServiceMock.Verify(w => w.ShowBucketLevelOperations(), Times.Once);
    }

    [Fact]
    public void ObjectLevelOperationsCommand_WhenExecuted_CallsShowObjectLevelOperations()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.ObjectLevelOperationsCommand.Execute(null);

        // Assert
        _windowServiceMock.Verify(w => w.ShowObjectLevelOperations(), Times.Once);
    }

    [Fact]
    public void Title_WhenSet_RaisesPropertyChanged()
    {
        // Arrange
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.Title))
            {
                raised = true;
            }
        };

        // Act
        sut.Title = "New Title";

        // Assert
        Assert.True(raised);
    }

    [Fact]
    public void StatusMessage_WhenSet_RaisesPropertyChanged()
    {
        // Arrange
        var sut = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.StatusMessage))
            {
                raised = true;
            }
        };

        // Act
        sut.StatusMessage = "Updated";

        // Assert
        Assert.True(raised);
    }
}
