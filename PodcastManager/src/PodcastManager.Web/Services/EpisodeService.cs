// Author: Mahedee Hasan
// Description: Implements episode business logic on top of the episode repository.
using PodcastManager.Web.Data.Repositories;
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public sealed class EpisodeService(IEpisodeRepository episodeRepository) : IEpisodeService
{
    public Task<IReadOnlyList<Episode>> GetAllAsync(CancellationToken cancellationToken = default)
        => episodeRepository.GetAllAsync(cancellationToken);

    public Task<Episode?> GetByIdAsync(int episodeId, CancellationToken cancellationToken = default)
        => episodeRepository.GetByIdAsync(episodeId, cancellationToken);

    public Task<IReadOnlyList<Episode>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => episodeRepository.GetByPodcastIdAsync(podcastId, cancellationToken);

    public async Task<IReadOnlyList<Episode>> SearchByTopicAsync(string topic, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).Where(episode => episode.Topic.Contains(topic, StringComparison.OrdinalIgnoreCase)).ToList();

    public async Task<IReadOnlyList<Episode>> SearchByHostAsync(string host, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).Where(episode => episode.Host.Contains(host, StringComparison.OrdinalIgnoreCase)).ToList();

    public async Task<IReadOnlyList<Episode>> GetMostPopularAsync(int count, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).OrderByDescending(episode => episode.PlayCount).Take(count).ToList();

    public async Task<IReadOnlyList<Episode>> GetMostRecentAsync(int count, CancellationToken cancellationToken = default)
        => (await episodeRepository.GetAllAsync(cancellationToken)).OrderByDescending(episode => episode.ReleaseDate).Take(count).ToList();

    public Task<Episode> CreateAsync(Episode episode, CancellationToken cancellationToken = default)
        => episodeRepository.AddAsync(episode, cancellationToken);

    public Task UpdateAsync(Episode episode, CancellationToken cancellationToken = default)
        => episodeRepository.UpdateAsync(episode, cancellationToken);

    public Task DeleteAsync(int episodeId, CancellationToken cancellationToken = default)
        => episodeRepository.DeleteAsync(episodeId, cancellationToken);
}