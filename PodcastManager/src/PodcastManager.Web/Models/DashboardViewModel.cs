// Author: Mahedee Hasan
// Description: View model for the admin/podcaster analytics dashboard.
namespace PodcastManager.Web.Models;

public sealed class DashboardViewModel
{
    public int PodcastCount { get; set; }

    public int EpisodeCount { get; set; }

    public int SubscriptionCount { get; set; }

    public int TotalCommentCount { get; set; }

    public IReadOnlyList<Episode> MostPopularEpisodes { get; set; } = [];

    public IReadOnlyList<Episode> MostRecentEpisodes { get; set; } = [];

    public IReadOnlyList<EpisodeDynamoStatViewModel> EpisodeStatsFromDynamoDb { get; set; } = [];
}