// Author: Mahedee Hasan

using EbookReader.Helpers;
using EbookReader.Models;
using EbookReader.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EbookReader.ViewModels;

/// <summary>
/// ViewModel for the Bookshelf window.
/// Displays a user's books sorted by bookmark time (most recently read first).
/// Double-clicking a book opens the Reader window.
/// </summary>
public sealed class BookshelfViewModel : BaseViewModel
{
    private readonly UserSession _session;
    private readonly IDynamoDbService _dynamoService;
    private readonly IWindowService _windowService;
    private readonly IDialogService _dialogService;

    private ObservableCollection<BookItem> _books = [];
    private BookItem? _selectedBook;
    private bool _isLoading;

    public string WelcomeMessage => $"Welcome, {_session.Username}!";

    public ObservableCollection<BookItem> Books
    {
        get => _books;
        private set => SetProperty(ref _books, value);
    }

    public BookItem? SelectedBook
    {
        get => _selectedBook;
        set => SetProperty(ref _selectedBook, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoadBooksCommand { get; }
    public ICommand OpenBookCommand  { get; }

    public BookshelfViewModel(UserSession session, IDynamoDbService dynamoService,
                              IWindowService windowService, IDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(dynamoService);
        ArgumentNullException.ThrowIfNull(windowService);
        ArgumentNullException.ThrowIfNull(dialogService);

        _session       = session;
        _dynamoService = dynamoService;
        _windowService = windowService;
        _dialogService = dialogService;

        LoadBooksCommand = new AsyncRelayCommand(LoadBooksAsync);
        OpenBookCommand  = new RelayCommand<BookItem>(OpenBook, b => b is not null);
    }

    private async Task LoadBooksAsync()
    {
        IsLoading = true;
        try
        {
            var books = await _dynamoService.GetBookshelfAsync(_session.Username)
                                            .ConfigureAwait(true);
            Books = new ObservableCollection<BookItem>(books);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load bookshelf: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void OpenBook(BookItem? book)
    {
        if (book is null) return;
        _windowService.ShowReader(_session, book);
    }
}
