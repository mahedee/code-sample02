// Author: Mahedee Hasan
// Description: Implements dashboard analytics using the relational repositories.
using PodcastManager.Web.Data;
using PodcastManager.Web.Data.Repositories;
using PodcastManager.Web.Models;
using Microsoft.Extensions.Logging;

namespace PodcastManager.Web.Services;

public sealed class AnalyticsService(
    IPodcastRepository podcastRepository,
    IEpisodeRepository episodeRepository,
    ISubscriptionRepository subscriptionRepository,
    CommentRepository commentRepository,
    ILogger<AnalyticsService> logger) : IAnalyticsService
{
    public async Task<IReadOnlyList<Episode>> GetMostPopularEpisodesAsync(int count, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).OrderByDescending(episode => episode.PlayCount).Take(count).ToList();

    public async Task<IReadOnlyList<Episode>> GetMostRecentEpisodesAsync(int count, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).OrderByDescending(episode => episode.ReleaseDate).Take(count).ToList();

    public async Task<int> GetPodcastCountAsync(CancellationToken cancellationToken = default)
        => (await podcastRepository.GetAllAsync(cancellationToken)).Count;

    public async Task<int> GetEpisodeCountAsync(CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).Count;

    public async Task<int> GetSubscriptionCountAsync(CancellationToken cancellationToken = default)
        => (await subscriptionRepository.GetAllAsync(cancellationToken)).Count;

    public async Task<int> GetTotalCommentCountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return (await commentRepository.GetAllAsync(cancellationToken)).Count;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Failed to aggregate total comment count from DynamoDB.");
            return 0;
        }
    }

    public async Task<IReadOnlyList<EpisodeDynamoStatViewModel>> GetEpisodeStatsFromDynamoDbAsync(int count, CancellationToken cancellationToken = default)
    {
        try
        {
            var comments = await commentRepository.GetAllAsync(cancellationToken);
            var episodes = await episodeRepository.GetAllAsync(cancellationToken);

            var episodesById = episodes.ToDictionary(episode => episode.EpisodeID);
            var stats = comments
                .Where(comment => int.TryParse(comment.EpisodeID, out _))
                .GroupBy(comment => int.Parse(comment.EpisodeID))
                .Where(group => episodesById.ContainsKey(group.Key))
                .Select(group => new EpisodeDynamoStatViewModel
                {
                    EpisodeID = group.Key,
                    Title = episodesById[group.Key].Title,
                    CommentCount = group.Count(),
                    UniqueCommenterCount = group
                        .Select(comment => comment.UserID)
                        .Where(userId => !string.IsNullOrWhiteSpace(userId))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Count(),
                    LastCommentAtUtc = group
                        .Select(comment => comment.Timestamp)
                        .DefaultIfEmpty()
                        .Max()
                })
                .OrderByDescending(item => item.CommentCount)
                .ThenBy(item => item.Title)
                .Take(count)
                .ToList();

            return stats;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Failed to aggregate episode stats from DynamoDB.");
            return [];
        }
    }
}