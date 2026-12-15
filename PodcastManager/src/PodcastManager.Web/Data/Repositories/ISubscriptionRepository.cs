// Author: Mahedee Hasan
// Description: Defines persistence operations for subscriptions.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Data.Repositories;

public interface ISubscriptionRepository
{
    Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Subscription>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<Subscription> AddAsync(Subscription subscription, CancellationToken cancellationToken = default);

    Task DeleteAsync(int subscriptionId, CancellationToken cancellationToken = default);
}