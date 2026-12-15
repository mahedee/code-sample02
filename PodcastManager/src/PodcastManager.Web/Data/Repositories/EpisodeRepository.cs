// Author: Mahedee Hasan
// Description: Entity Framework Core repository for episode data.
using PodcastManager.Web.Data;
using PodcastManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace PodcastManager.Web.Data.Repositories;

public sealed class EpisodeRepository(ApplicationDbContext context) : IEpisodeRepository
{
    public async Task<IReadOnlyList<Episode>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Episodes.AsNoTracking().OrderByDescending(episode => episode.ReleaseDate).ToListAsync(cancellationToken);

    public async Task<Episode?> GetByIdAsync(int episodeId, CancellationToken cancellationToken = default)
        => await context.Episodes.AsNoTracking().FirstOrDefaultAsync(episode => episode.EpisodeID == episodeId, cancellationToken);

    public async Task<IReadOnlyList<Episode>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => await context.Episodes.AsNoTracking().Where(episode => episode.PodcastID == podcastId).OrderByDescending(episode => episode.ReleaseDate).ToListAsync(cancellationToken);

    public async Task<Episode> AddAsync(Episode episode, CancellationToken cancellationToken = default)
    {
        context.Episodes.Add(episode);
        await context.SaveChangesAsync(cancellationToken);
        return episode;
    }

    public async Task UpdateAsync(Episode episode, CancellationToken cancellationToken = default)
    {
        context.Episodes.Update(episode);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int episodeId, CancellationToken cancellationToken = default)
    {
        var episode = await context.Episodes.FirstOrDefaultAsync(item => item.EpisodeID == episodeId, cancellationToken);
        if (episode is null)
        {
            return;
        }

        context.Episodes.Remove(episode);
        await context.SaveChangesAsync(cancellationToken);
    }
}