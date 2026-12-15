// Author: Mahedee Hasan
// Description: View model used to create and edit podcast episodes with optional media uploads.
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace PodcastManager.Web.Models;

public sealed class EpisodeFormViewModel
{
    public int EpisodeID { get; set; }

    [Required]
    public int PodcastID { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Host { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public DateTime ReleaseDate { get; set; } = DateTime.UtcNow;

    [Range(1, 600)]
    public int DurationMinutes { get; set; } = 30;

    [Range(0, int.MaxValue)]
    public int PlayCount { get; set; }

    [StringLength(2048)]
    public string? ExistingAudioFileUrl { get; set; }

    [StringLength(2048)]
    public string? ExistingVideoFileUrl { get; set; }

    public IFormFile? AudioFile { get; set; }

    public IFormFile? VideoFile { get; set; }

    public bool ReplaceAudio { get; set; }

    public bool ReplaceVideo { get; set; }
}