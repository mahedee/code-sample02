// Author: Mahedee Hasan
// Description: Represents a podcast that groups related episodes.
namespace PodcastManager.Web.Models;

public sealed class Podcast
{
    public int PodcastID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string CreatorID { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}