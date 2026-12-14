// Author: Mahedee Hasan

using EbookReader.Models;

namespace EbookReader.Services;

/// <summary>
/// Provides DynamoDB operations for the Bookshelf application.
/// </summary>
public interface IDynamoDbService
{
    /// <summary>
    /// Validates a user's credentials against the DynamoDB Bookshelf table.
    /// Returns true if the username and password match.
    /// </summary>
    Task<bool> ValidateLoginAsync(string username, string password);

    /// <summary>
    /// Retrieves all books on the user's bookshelf, sorted by bookmark time
    /// descending (most recently read first).
    /// </summary>
    Task<List<BookItem>> GetBookshelfAsync(string username);

    /// <summary>
    /// Updates the bookmark page and timestamp for the given book in DynamoDB.
    /// </summary>
    Task UpdateBookmarkAsync(string username, string bookId, int page);
}
