// Author: Mahedee Hasan
// Description: View model used to create and edit podcasts.
using System.ComponentModel.DataAnnotations;

namespace PodcastManager.Web.Models;

public sealed class PodcastFormViewModel
{
    public int PodcastID { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}