// Author: Mahedee Hasan

using EbookReader.Models;
using EbookReader.Services;
using EbookReader.ViewModels;
using Moq;
using System.IO;
using Xunit;

namespace EbookReader.Tests.ViewModels;

public sealed class ReaderViewModelTests
{
    private static readonly UserSession TestSession =
        new() { Username = "alice" };

    private static readonly BookItem TestBook =
        new("b1", "Clean Code", "Robert C. Martin", "books/clean-code.pdf",
            "ebook-s3-001", 42, "2026-06-01T10:00:00Z");

    private readonly Mock<IS3Service>      _s3Mock      = new();
    private readonly Mock<IDynamoDbService> _dynamoMock  = new();
    private readonly Mock<IDialogService>  _dialogMock  = new();

    private ReaderViewModel CreateSut() =>
        new(TestSession, TestBook, _s3Mock.Object, _dynamoMock.Object, _dialogMock.Object);

    // ── Constructor ──────────────────────────────────────────────────

    [Fact]
    public void Constructor_WhenCreated_TitleEqualsBookTitle()
    {
        var sut = CreateSut();
        Assert.Equal("Clean Code", sut.Title);
    }

    [Fact]
    public void Constructor_WhenCreated_InitialPageEqualsBookmarkPage()
    {
        var sut = CreateSut();
        Assert.Equal(42, sut.InitialPage);
    }

    [Fact]
    public void Constructor_WhenCreated_DocumentStreamIsNull()
    {
        var sut = CreateSut();
        Assert.Null(sut.DocumentStream);
    }

    [Fact]
    public void Constructor_WithNullSession_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ReaderViewModel(null!, TestBook, _s3Mock.Object, _dynamoMock.Object, _dialogMock.Object));
    }

    [Fact]
    public void Constructor_WithNullBook_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ReaderViewModel(TestSession, null!, _s3Mock.Object, _dynamoMock.Object, _dialogMock.Object));
    }

    // ── LoadDocumentCommand ───────────────────────────────────────────

    [Fact]
    public async Task LoadDocumentCommand_WhenExecuted_SetsDocumentStream()
    {
        var stream = new MemoryStream([0x25, 0x50, 0x44, 0x46]); // %PDF
        _s3Mock.Setup(s => s.GetBookStreamAsync(
                    TestBook.BucketName, TestBook.S3Key, It.IsAny<CancellationToken>()))
               .ReturnsAsync(stream);

        var sut = CreateSut();
        sut.LoadDocumentCommand.Execute(null);
        await Task.Delay(200);

        Assert.NotNull(sut.DocumentStream);
        Assert.False(sut.IsLoading);
    }

    [Fact]
    public async Task LoadDocumentCommand_WhenS3Throws_ShowsErrorAndStreamRemainsNull()
    {
        _s3Mock.Setup(s => s.GetBookStreamAsync(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
               .ThrowsAsync(new Exception("S3 error"));

        var sut = CreateSut();
        sut.LoadDocumentCommand.Execute(null);
        await Task.Delay(200);

        Assert.Null(sut.DocumentStream);
        _dialogMock.Verify(d => d.ShowError(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    // ── SaveBookmarkAsync ─────────────────────────────────────────────

    [Fact]
    public async Task SaveBookmarkAsync_WhenCalled_UpdatesDynamoDB()
    {
        _dynamoMock.Setup(d => d.UpdateBookmarkAsync("alice", "b1", 55))
                   .Returns(Task.CompletedTask);

        var sut = CreateSut();
        await sut.SaveBookmarkAsync(55);

        _dynamoMock.Verify(d => d.UpdateBookmarkAsync("alice", "b1", 55), Times.Once);
    }

    [Fact]
    public async Task SaveBookmarkAsync_WhenDynamoThrows_ShowsErrorDialog()
    {
        _dynamoMock.Setup(d => d.UpdateBookmarkAsync(It.IsAny<string>(), It.IsAny<string>(),
                                                      It.IsAny<int>()))
                   .ThrowsAsync(new Exception("DynamoDB error"));

        var sut = CreateSut();
        await sut.SaveBookmarkAsync(10);

        _dialogMock.Verify(d => d.ShowError(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    // ── InitialPage default ───────────────────────────────────────────

    [Fact]
    public void InitialPage_WhenBookmarkPageIsZero_ReturnsOne()
    {
        var book = TestBook with { BookmarkPage = 0 };
        var sut  = new ReaderViewModel(TestSession, book, _s3Mock.Object,
                                       _dynamoMock.Object, _dialogMock.Object);
        Assert.Equal(1, sut.InitialPage);
    }
}
