// Author: Mahedee Hasan
// Description: View model that combines a podcast with its episodes for the details page.
namespace PodcastManager.Web.Models;

public sealed class PodcastDetailsViewModel
{
    public Podcast Podcast { get; set; } = new();

    public IReadOnlyList<Episode> Episodes { get; set; } = [];

    public bool IsSubscribed { get; set; }

    public int SubscriberCount { get; set; }
}