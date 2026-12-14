// Author: Mahedee Hasan

using EbookReader.Models;

namespace EbookReader.Services;

/// <summary>Abstracts window navigation to keep ViewModels free of WPF types.</summary>
public interface IWindowService
{
    /// <summary>Opens the Bookshelf window for the authenticated user.</summary>
    void ShowBookshelf(UserSession session);

    /// <summary>Opens the Reader window for the selected book.</summary>
    void ShowReader(UserSession session, BookItem book);
}
