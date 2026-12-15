// Author: Mahedee Hasan
// Description: View model used to edit existing comments with ownership and age validation.
using System.ComponentModel.DataAnnotations;

namespace PodcastManager.Web.Models;

public sealed class CommentEditViewModel
{
    [Required]
    public string EpisodeID { get; set; } = string.Empty;

    [Required]
    public string CommentID { get; set; } = string.Empty;

    [Required]
    public string PodcastID { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}