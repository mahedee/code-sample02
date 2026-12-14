// Author: Mahedee Hasan

using EbookReader.Models;
using EbookReader.Services;
using EbookReader.ViewModels;
using Moq;
using Xunit;

namespace EbookReader.Tests.ViewModels;

public sealed class LoginViewModelTests
{
    private readonly Mock<IDynamoDbService> _dynamoMock   = new();
    private readonly Mock<IWindowService>  _windowMock   = new();
    private readonly Mock<IDialogService>  _dialogMock   = new();

    private LoginViewModel CreateSut() =>
        new(_dynamoMock.Object, _windowMock.Object, _dialogMock.Object);

    // ── Constructor ──────────────────────────────────────────────────

    [Fact]
    public void Constructor_WhenCreated_LoginCommandIsInitialised()
    {
        var sut = CreateSut();
        Assert.NotNull(sut.LoginCommand);
    }

    [Fact]
    public void Constructor_WithNullDynamoService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LoginViewModel(null!, _windowMock.Object, _dialogMock.Object));
    }

    [Fact]
    public void Constructor_WithNullWindowService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LoginViewModel(_dynamoMock.Object, null!, _dialogMock.Object));
    }

    [Fact]
    public void Constructor_WithNullDialogService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LoginViewModel(_dynamoMock.Object, _windowMock.Object, null!));
    }

    // ── CanLogin ─────────────────────────────────────────────────────

    [Fact]
    public void CanLogin_WhenUsernameAndPasswordEmpty_ReturnsFalse()
    {
        var sut = CreateSut();
        Assert.False(sut.CanLogin);
    }

    [Fact]
    public void CanLogin_WhenUsernameSetAndPasswordEmpty_ReturnsFalse()
    {
        var sut = CreateSut();
        sut.Username = "alice";
        Assert.False(sut.CanLogin);
    }

    [Fact]
    public void CanLogin_WhenBothSet_ReturnsTrue()
    {
        var sut = CreateSut();
        sut.Username = "alice";
        sut.Password = "secret";
        Assert.True(sut.CanLogin);
    }

    // ── Login success ─────────────────────────────────────────────────

    [Fact]
    public async Task LoginCommand_WhenCredentialsValid_ShowsBookshelfAndRequestsClose()
    {
        _dynamoMock.Setup(d => d.ValidateLoginAsync("alice", "secret"))
                   .ReturnsAsync(true);

        var sut = CreateSut();
        sut.Username = "alice";
        sut.Password = "secret";

        var closeRaised = false;
        sut.RequestClose += (_, _) => closeRaised = true;

        sut.LoginCommand.Execute(null);
        await Task.Delay(100); // allow async execution

        _windowMock.Verify(w => w.ShowBookshelf(It.Is<UserSession>(s => s.Username == "alice")),
                           Times.Once);
        Assert.True(closeRaised);
        Assert.Empty(sut.ErrorMessage);
    }

    // ── Login failure ─────────────────────────────────────────────────

    [Fact]
    public async Task LoginCommand_WhenCredentialsInvalid_SetsErrorMessage()
    {
        _dynamoMock.Setup(d => d.ValidateLoginAsync(It.IsAny<string>(), It.IsAny<string>()))
                   .ReturnsAsync(false);

        var sut = CreateSut();
        sut.Username = "alice";
        sut.Password = "wrong";

        sut.LoginCommand.Execute(null);
        await Task.Delay(100);

        Assert.NotEmpty(sut.ErrorMessage);
        _windowMock.Verify(w => w.ShowBookshelf(It.IsAny<UserSession>()), Times.Never);
    }

    // ── PropertyChanged ───────────────────────────────────────────────

    [Fact]
    public void Username_WhenSet_RaisesPropertyChanged()
    {
        var sut    = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(sut.Username)) raised = true; };

        sut.Username = "alice";

        Assert.True(raised);
    }

    [Fact]
    public void Password_WhenSet_RaisesPropertyChanged()
    {
        var sut    = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(sut.Password)) raised = true; };

        sut.Password = "secret";

        Assert.True(raised);
    }
}
