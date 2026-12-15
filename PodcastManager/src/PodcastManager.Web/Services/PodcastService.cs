// Author: Mahedee Hasan
// Description: Implements podcast business logic on top of the podcast repository.
using PodcastManager.Web.Data.Repositories;
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public sealed class PodcastService(IPodcastRepository podcastRepository) : IPodcastService
{
    public Task<IReadOnlyList<Podcast>> GetAllAsync(CancellationToken cancellationToken = default)
        => podcastRepository.GetAllAsync(cancellationToken);

    public Task<Podcast?> GetByIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => podcastRepository.GetByIdAsync(podcastId, cancellationToken);

    public Task<Podcast> CreateAsync(Podcast podcast, CancellationToken cancellationToken = default)
        => podcastRepository.AddAsync(podcast, cancellationToken);

    public Task UpdateAsync(Podcast podcast, CancellationToken cancellationToken = default)
        => podcastRepository.UpdateAsync(podcast, cancellationToken);

    public Task DeleteAsync(int podcastId, CancellationToken cancellationToken = default)
        => podcastRepository.DeleteAsync(podcastId, cancellationToken);
}