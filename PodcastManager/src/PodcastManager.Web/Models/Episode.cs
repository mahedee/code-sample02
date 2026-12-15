// Author: Mahedee Hasan
// Description: Represents a podcast episode stored in the relational database.
namespace PodcastManager.Web.Models;

public sealed class Episode
{
    public int EpisodeID { get; set; }

    public int PodcastID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Host { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public DateTime ReleaseDate { get; set; }

    public int DurationMinutes { get; set; }

    public int PlayCount { get; set; }

    public bool IsApproved { get; set; } = true;

    public string? AudioFileUrl { get; set; }

    public string? VideoFileUrl { get; set; }

    public string CreatedByUserID { get; set; } = string.Empty;
}