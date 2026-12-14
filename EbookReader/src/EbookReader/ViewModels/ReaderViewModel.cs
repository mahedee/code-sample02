// Author: Mahedee Hasan

using EbookReader.Helpers;
using EbookReader.Models;
using EbookReader.Services;
using System.IO;
using System.Windows.Input;

namespace EbookReader.ViewModels;

/// <summary>
/// ViewModel for the Reader window.
/// Streams the PDF from S3 into memory and tracks the current reading page.
/// The bookmark is saved when the user clicks Bookmark or closes the window.
/// </summary>
public sealed class ReaderViewModel : BaseViewModel
{
    private readonly UserSession _session;
    private readonly BookItem _book;
    private readonly IS3Service _s3Service;
    private readonly IDynamoDbService _dynamoService;
    private readonly IDialogService _dialogService;

    private MemoryStream? _documentStream;
    private bool _isLoading;

    public string Title       => _book.Title;
    public string Author      => _book.Author;
    public int    InitialPage => _book.BookmarkPage > 0 ? _book.BookmarkPage : 1;

    public MemoryStream? DocumentStream
    {
        get => _documentStream;
        private set => SetProperty(ref _documentStream, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoadDocumentCommand { get; }

    public ReaderViewModel(UserSession session, BookItem book,
                           IS3Service s3Service, IDynamoDbService dynamoService,
                           IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(s3Service);
        ArgumentNullException.ThrowIfNull(dynamoService);
        ArgumentNullException.ThrowIfNull(dialogService);

        _session       = session;
        _book          = book;
        _s3Service     = s3Service;
        _dynamoService = dynamoService;
        _dialogService = dialogService;

        LoadDocumentCommand = new AsyncRelayCommand(LoadDocumentAsync);
    }

    private async Task LoadDocumentAsync()
    {
        IsLoading = true;
        try
        {
            DocumentStream = await _s3Service
                .GetBookStreamAsync(_book.BucketName, _book.S3Key)
                .ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load book: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Persists the current page number to DynamoDB.
    /// Called from the code-behind when the Bookmark button is clicked
    /// or the window is closing.
    /// </summary>
    public async Task SaveBookmarkAsync(int currentPage)
    {
        try
        {
            await _dynamoService
                .UpdateBookmarkAsync(_session.Username, _book.BookId, currentPage)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to save bookmark: {ex.Message}");
        }
    }
}
