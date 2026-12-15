// Author: Mahedee Hasan
// Description: Represents a subscription relationship between a user and a podcast.
namespace PodcastManager.Web.Models;

public sealed class Subscription
{
    public int SubscriptionID { get; set; }

    public string UserID { get; set; } = string.Empty;

    public int PodcastID { get; set; }

    public DateTime SubscribedDate { get; set; }
}