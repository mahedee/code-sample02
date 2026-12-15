// Author: Mahedee Hasan
// Description: Defines podcast business operations.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public interface IPodcastService
{
    Task<IReadOnlyList<Podcast>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Podcast?> GetByIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<Podcast> CreateAsync(Podcast podcast, CancellationToken cancellationToken = default);

    Task UpdateAsync(Podcast podcast, CancellationToken cancellationToken = default);

    Task DeleteAsync(int podcastId, CancellationToken cancellationToken = default);
}