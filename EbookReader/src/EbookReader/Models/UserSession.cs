// Author: Mahedee Hasan

namespace EbookReader.Models;

/// <summary>
/// Holds the authenticated user context for the current session.
/// </summary>
public sealed class UserSession
{
    public string Username { get; init; } = string.Empty;
}
