// Author: Mahedee Hasan
// Description: Entity Framework Core repository for subscription data.
using PodcastManager.Web.Data;
using PodcastManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace PodcastManager.Web.Data.Repositories;

public sealed class SubscriptionRepository(ApplicationDbContext context) : ISubscriptionRepository
{
    public async Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Subscriptions.AsNoTracking().OrderByDescending(subscription => subscription.SubscribedDate).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Subscription>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => await context.Subscriptions.AsNoTracking().Where(subscription => subscription.PodcastID == podcastId).OrderByDescending(subscription => subscription.SubscribedDate).ToListAsync(cancellationToken);

    public async Task<Subscription> AddAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        context.Subscriptions.Add(subscription);
        await context.SaveChangesAsync(cancellationToken);
        return subscription;
    }

    public async Task DeleteAsync(int subscriptionId, CancellationToken cancellationToken = default)
    {
        var subscription = await context.Subscriptions.FirstOrDefaultAsync(item => item.SubscriptionID == subscriptionId, cancellationToken);
        if (subscription is null)
        {
            return;
        }

        context.Subscriptions.Remove(subscription);
        await context.SaveChangesAsync(cancellationToken);
    }
}