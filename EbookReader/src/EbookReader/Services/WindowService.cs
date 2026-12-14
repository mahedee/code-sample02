// Author: Mahedee Hasan

using EbookReader.Models;

namespace EbookReader.Services;

/// <summary>
/// WPF implementation of <see cref="IWindowService"/>.
/// Window factories are injected as delegates so this class stays free of
/// concrete View types and can be wired in the composition root (App.xaml.cs).
/// </summary>
public sealed class WindowService : IWindowService
{
    private readonly Action<UserSession> _showBookshelf;
    private readonly Action<UserSession, BookItem> _showReader;

    public WindowService(Action<UserSession> showBookshelf, Action<UserSession, BookItem> showReader)
    {
        ArgumentNullException.ThrowIfNull(showBookshelf);
        ArgumentNullException.ThrowIfNull(showReader);
        _showBookshelf = showBookshelf;
        _showReader    = showReader;
    }

    public void ShowBookshelf(UserSession session) => _showBookshelf(session);
    public void ShowReader(UserSession session, BookItem book) => _showReader(session, book);
}
