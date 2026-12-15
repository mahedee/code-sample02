// Author: Mahedee Hasan
// Description: Defines subscription business operations.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public interface ISubscriptionService
{
    Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Subscription>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default);

    Task<Subscription> CreateAsync(Subscription subscription, CancellationToken cancellationToken = default);

    Task DeleteAsync(int subscriptionId, CancellationToken cancellationToken = default);
}