// Author: Mahedee Hasan
// Description: Defines analytics queries for dashboard reporting.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public interface IAnalyticsService
{
    Task<IReadOnlyList<Episode>> GetMostPopularEpisodesAsync(int count, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> GetMostRecentEpisodesAsync(int count, CancellationToken cancellationToken = default);

    Task<int> GetPodcastCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetEpisodeCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetSubscriptionCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetTotalCommentCountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EpisodeDynamoStatViewModel>> GetEpisodeStatsFromDynamoDbAsync(int count, CancellationToken cancellationToken = default);
}