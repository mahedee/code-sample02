// Author: Mahedee Hasan
// Description: Defines episode business operations.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public interface IEpisodeService
{
    Task<IReadOnlyList<Episode>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Episode?> GetByIdAsync(int episodeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> SearchByTopicAsync(string topic, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> SearchByHostAsync(string host, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> GetMostPopularAsync(int count, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> GetMostRecentAsync(int count, CancellationToken cancellationToken = default);

    Task<Episode> CreateAsync(Episode episode, CancellationToken cancellationToken = default);

    Task UpdateAsync(Episode episode, CancellationToken cancellationToken = default);

    Task DeleteAsync(int episodeId, CancellationToken cancellationToken = default);
}