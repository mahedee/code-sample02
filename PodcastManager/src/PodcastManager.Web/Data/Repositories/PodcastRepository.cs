// Author: Mahedee Hasan
// Description: Entity Framework Core repository for podcast data.
using PodcastManager.Web.Data;
using PodcastManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace PodcastManager.Web.Data.Repositories;

public sealed class PodcastRepository(ApplicationDbContext context) : IPodcastRepository
{
    public async Task<IReadOnlyList<Podcast>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Podcasts.AsNoTracking().OrderBy(podcast => podcast.Title).ToListAsync(cancellationToken);

    public async Task<Podcast?> GetByIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => await context.Podcasts.AsNoTracking().FirstOrDefaultAsync(podcast => podcast.PodcastID == podcastId, cancellationToken);

    public async Task<Podcast> AddAsync(Podcast podcast, CancellationToken cancellationToken = default)
    {
        context.Podcasts.Add(podcast);
        await context.SaveChangesAsync(cancellationToken);
        return podcast;
    }

    public async Task UpdateAsync(Podcast podcast, CancellationToken cancellationToken = default)
    {
        context.Podcasts.Update(podcast);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int podcastId, CancellationToken cancellationToken = default)
    {
        var podcast = await context.Podcasts.FirstOrDefaultAsync(item => item.PodcastID == podcastId, cancellationToken);
        if (podcast is null)
        {
            return;
        }

        context.Podcasts.Remove(podcast);
        await context.SaveChangesAsync(cancellationToken);
    }
}