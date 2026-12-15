// Author: Mahedee Hasan
// Description: Represents per-episode analytics aggregated from DynamoDB comments.
namespace PodcastManager.Web.Models;

public sealed record EpisodeDynamoStatViewModel
{
    public int EpisodeID { get; init; }

    public string Title { get; init; } = string.Empty;

    public int CommentCount { get; init; }

    public int UniqueCommenterCount { get; init; }

    public DateTime? LastCommentAtUtc { get; init; }
}
