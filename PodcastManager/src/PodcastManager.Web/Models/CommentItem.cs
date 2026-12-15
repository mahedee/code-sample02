// Author: Mahedee Hasan
// Description: Represents a comment record that will later be stored in DynamoDB.
namespace PodcastManager.Web.Models;

public sealed class CommentItem
{
    public string EpisodeID { get; set; } = string.Empty;

    public string PodcastID { get; set; } = string.Empty;

    public string CommentID { get; set; } = string.Empty;

    public string UserID { get; set; } = string.Empty;

    public string UserDisplayName { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}