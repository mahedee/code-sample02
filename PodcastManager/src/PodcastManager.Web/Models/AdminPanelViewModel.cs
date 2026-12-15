// Author: Mahedee Hasan
// Description: View model for admin user management and episode approval tasks.
namespace PodcastManager.Web.Models;

public sealed record AdminUserSummaryViewModel
{
    public string UserId { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string CurrentRole { get; init; } = string.Empty;
}

public sealed class AdminPanelViewModel
{
    public IReadOnlyList<AdminUserSummaryViewModel> Users { get; set; } = [];

    public IReadOnlyList<Episode> PendingEpisodes { get; set; } = [];
}
