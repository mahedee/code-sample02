// Author: Mahedee Hasan
// Description: Implements subscription business logic on top of the subscription repository.
using PodcastManager.Web.Data.Repositories;
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public sealed class SubscriptionService(ISubscriptionRepository subscriptionRepository) : ISubscriptionService
{
    public Task<IReadOnlyList<Subscription>> GetAllAsync(CancellationToken cancellationToken = default)
        => subscriptionRepository.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<Subscription>> GetByPodcastIdAsync(int podcastId, CancellationToken cancellationToken = default)
        => subscriptionRepository.GetByPodcastIdAsync(podcastId, cancellationToken);

    public Task<Subscription> CreateAsync(Subscription subscription, CancellationToken cancellationToken = default)
        => subscriptionRepository.AddAsync(subscription, cancellationToken);

    public Task DeleteAsync(int subscriptionId, CancellationToken cancellationToken = default)
        => subscriptionRepository.DeleteAsync(subscriptionId, cancellationToken);
}