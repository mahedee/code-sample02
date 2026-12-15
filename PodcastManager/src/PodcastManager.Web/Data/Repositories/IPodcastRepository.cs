// Author: Mahedee Hasan
// Description: Defines persistence operations for podcasts.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Data.Repositories;

public interface IPodcastRepository
{
    Task<IReadOnlyList<Podcast>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Podcast?> GetByIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<Podcast> AddAsync(Podcast podcast, CancellationToken cancellationToken = default);

    Task UpdateAsync(Podcast podcast, CancellationToken cancellationToken = default);

    Task DeleteAsync(int podcastId, CancellationToken cancellationToken = default);
}