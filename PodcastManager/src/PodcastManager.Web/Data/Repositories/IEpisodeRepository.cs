// Author: Mahedee Hasan
// Description: Defines persistence operations for episodes.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Data.Repositories;

public interface IEpisodeRepository
{
    Task<IReadOnlyList<Episode>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Episode?> GetByIdAsync(int episodeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Episode>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<Episode> AddAsync(Episode episode, CancellationToken cancellationToken = default);

    Task UpdateAsync(Episode episode, CancellationToken cancellationToken = default);

    Task DeleteAsync(int episodeId, CancellationToken cancellationToken = default);
}