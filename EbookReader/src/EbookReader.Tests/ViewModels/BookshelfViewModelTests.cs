// Author: Mahedee Hasan

using EbookReader.Models;
using EbookReader.Services;
using EbookReader.ViewModels;
using Moq;
using Xunit;

namespace EbookReader.Tests.ViewModels;

public sealed class BookshelfViewModelTests
{
    private static readonly UserSession TestSession = new() { Username = "alice" };

    private readonly Mock<IDynamoDbService> _dynamoMock  = new();
    private readonly Mock<IWindowService>   _windowMock  = new();
    private readonly Mock<IDialogService>   _dialogMock  = new();

    private BookshelfViewModel CreateSut() =>
        new(TestSession, _dynamoMock.Object, _windowMock.Object, _dialogMock.Object);

    // ── Constructor ──────────────────────────────────────────────────

    [Fact]
    public void Constructor_WhenCreated_WelcomeMessageContainsUsername()
    {
        var sut = CreateSut();
        Assert.Contains("alice", sut.WelcomeMessage);
    }

    [Fact]
    public void Constructor_WhenCreated_BooksIsEmpty()
    {
        var sut = CreateSut();
        Assert.Empty(sut.Books);
    }

    [Fact]
    public void Constructor_WhenCreated_CommandsAreInitialised()
    {
        var sut = CreateSut();
        Assert.NotNull(sut.LoadBooksCommand);
        Assert.NotNull(sut.OpenBookCommand);
    }

    [Fact]
    public void Constructor_WithNullSession_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new BookshelfViewModel(null!, _dynamoMock.Object, _windowMock.Object, _dialogMock.Object));
    }

    // ── LoadBooksCommand ──────────────────────────────────────────────

    [Fact]
    public async Task LoadBooksCommand_WhenExecuted_PopulatesBooks()
    {
        var books = new List<BookItem>
        {
            new("b1", "Clean Code", "Martin", "key1.pdf", "bucket", 5, "2026-06-01T10:00:00Z"),
            new("b2", "Refactoring", "Fowler", "key2.pdf", "bucket", 1, "2026-05-01T10:00:00Z")
        };

        _dynamoMock.Setup(d => d.GetBookshelfAsync("alice")).ReturnsAsync(books);

        var sut = CreateSut();
        sut.LoadBooksCommand.Execute(null);
        await Task.Delay(200);

        Assert.Equal(2, sut.Books.Count);
    }

    [Fact]
    public async Task LoadBooksCommand_WhenDynamoThrows_ShowsErrorDialog()
    {
        _dynamoMock.Setup(d => d.GetBookshelfAsync(It.IsAny<string>()))
                   .ThrowsAsync(new Exception("Network error"));

        var sut = CreateSut();
        sut.LoadBooksCommand.Execute(null);
        await Task.Delay(200);

        _dialogMock.Verify(d => d.ShowError(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        Assert.Empty(sut.Books);
    }

    // ── OpenBookCommand ───────────────────────────────────────────────

    [Fact]
    public void OpenBookCommand_WhenBookSelected_CallsShowReader()
    {
        var book = new BookItem("b1", "Clean Code", "Martin", "key.pdf", "bucket", 1,
                                "2026-06-01T10:00:00Z");

        var sut = CreateSut();
        sut.OpenBookCommand.Execute(book);

        _windowMock.Verify(w => w.ShowReader(TestSession, book), Times.Once);
    }

    [Fact]
    public void OpenBookCommand_WhenNullPassed_DoesNotCallShowReader()
    {
        var sut = CreateSut();
        sut.OpenBookCommand.Execute(null);

        _windowMock.Verify(w => w.ShowReader(It.IsAny<UserSession>(), It.IsAny<BookItem>()),
                           Times.Never);
    }

    // ── PropertyChanged ───────────────────────────────────────────────

    [Fact]
    public void SelectedBook_WhenSet_RaisesPropertyChanged()
    {
        var sut    = CreateSut();
        var raised = false;
        sut.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(sut.SelectedBook)) raised = true;
        };

        sut.SelectedBook = new BookItem("b1", "T", "A", "k", "bkt", 1, "2026-01-01T00:00:00Z");

        Assert.True(raised);
    }
}
