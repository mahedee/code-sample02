// Author: Mahedee Hasan

namespace EbookReader.Models;

/// <summary>
/// Represents a book entry on a user's bookshelf, including reading progress.
/// </summary>
public sealed record BookItem(
    string BookId,
    string Title,
    string Author,
    string S3Key,
    string BucketName,
    int    BookmarkPage,
    string BookmarkTime   // ISO-8601, e.g. "2026-01-15T10:30:00Z"
);
