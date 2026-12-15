// Author: Mahedee Hasan
// Description: MVC controller that provides podcast episode management and media uploads.
using System.Security.Claims;
using PodcastManager.Web.Models;
using PodcastManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PodcastManager.Web.Controllers;

public sealed class EpisodesController(IEpisodeService episodeService, IPodcastService podcastService, IMediaStorageService mediaStorageService, ICommentService commentService, UserManager<IdentityUser> userManager) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? searchTerm, string? searchBy)
    {
        IReadOnlyList<Episode> episodes;

        if (!string.IsNullOrWhiteSpace(searchTerm) && string.Equals(searchBy, "host", StringComparison.OrdinalIgnoreCase))
        {
            episodes = await episodeService.SearchByHostAsync(searchTerm);
        }
        else if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            episodes = await episodeService.SearchByTopicAsync(searchTerm);
        }
        else
        {
            episodes = await episodeService.GetMostRecentAsync(100);
        }

        if (!CanCurrentUserViewUnapprovedEpisodes())
        {
            episodes = episodes.Where(episode => episode.IsApproved).ToList();
        }

        ViewBag.SearchTerm = searchTerm;
        ViewBag.SearchBy = searchBy ?? "topic";
        return View(episodes);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Popular()
    {
        var episodes = await episodeService.GetMostPopularAsync(10);
        if (!CanCurrentUserViewUnapprovedEpisodes())
        {
            episodes = episodes.Where(episode => episode.IsApproved).ToList();
        }

        return View(episodes);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Recent()
    {
        var episodes = await episodeService.GetMostRecentAsync(10);
        if (!CanCurrentUserViewUnapprovedEpisodes())
        {
            episodes = episodes.Where(episode => episode.IsApproved).ToList();
        }

        return View(episodes);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var episode = await episodeService.GetByIdAsync(id);
        if (episode is null)
        {
            return NotFound();
        }

        if (!episode.IsApproved && !CanCurrentUserViewUnapprovedEpisodes())
        {
            return NotFound();
        }

        var comments = await commentService.GetByEpisodeIdAsync(id.ToString());
        await PopulateCommentDisplayNamesAsync(comments);

        ViewBag.Comments = comments;
        ViewBag.NewCommentEpisodeId = id;
        ViewBag.NewCommentPodcastId = episode.PodcastID;
        return View(episode);
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Podcasts = await podcastService.GetAllAsync();
        return View(new EpisodeFormViewModel { ReleaseDate = DateTime.UtcNow });
    }

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EpisodeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Podcasts = await podcastService.GetAllAsync();
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var episode = new Episode
        {
            PodcastID = model.PodcastID,
            Title = model.Title,
            Host = model.Host,
            Topic = model.Topic,
            ReleaseDate = model.ReleaseDate,
            DurationMinutes = model.DurationMinutes,
            PlayCount = model.PlayCount,
            IsApproved = User.IsInRole("Admin"),
            CreatedByUserID = userId
        };

        if (model.AudioFile is not null && model.AudioFile.Length > 0)
        {
            await using var audioStream = model.AudioFile.OpenReadStream();
            episode.AudioFileUrl = await mediaStorageService.UploadAudioAsync(audioStream, model.AudioFile.FileName);
        }

        if (model.VideoFile is not null && model.VideoFile.Length > 0)
        {
            await using var videoStream = model.VideoFile.OpenReadStream();
            episode.VideoFileUrl = await mediaStorageService.UploadVideoAsync(videoStream, model.VideoFile.FileName);
        }

        await episodeService.CreateAsync(episode);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var episode = await episodeService.GetByIdAsync(id);
        if (episode is null)
        {
            return NotFound();
        }

        ViewBag.Podcasts = await podcastService.GetAllAsync();
        return View(new EpisodeFormViewModel
        {
            EpisodeID = episode.EpisodeID,
            PodcastID = episode.PodcastID,
            Title = episode.Title,
            Host = episode.Host,
            Topic = episode.Topic,
            ReleaseDate = episode.ReleaseDate,
            DurationMinutes = episode.DurationMinutes,
            PlayCount = episode.PlayCount,
            ExistingAudioFileUrl = episode.AudioFileUrl,
            ExistingVideoFileUrl = episode.VideoFileUrl
        });
    }

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EpisodeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Podcasts = await podcastService.GetAllAsync();
            return View(model);
        }

        var existingEpisode = await episodeService.GetByIdAsync(model.EpisodeID);
        if (existingEpisode is null)
        {
            return NotFound();
        }

        existingEpisode.PodcastID = model.PodcastID;
        existingEpisode.Title = model.Title;
        existingEpisode.Host = model.Host;
        existingEpisode.Topic = model.Topic;
        existingEpisode.ReleaseDate = model.ReleaseDate;
        existingEpisode.DurationMinutes = model.DurationMinutes;
        existingEpisode.PlayCount = model.PlayCount;

        if (model.ReplaceAudio && model.AudioFile is not null && model.AudioFile.Length > 0)
        {
            if (!string.IsNullOrWhiteSpace(existingEpisode.AudioFileUrl))
            {
                await mediaStorageService.DeleteAsync(existingEpisode.AudioFileUrl);
            }

            await using var audioStream = model.AudioFile.OpenReadStream();
            existingEpisode.AudioFileUrl = await mediaStorageService.UploadAudioAsync(audioStream, model.AudioFile.FileName);
        }

        if (model.ReplaceVideo && model.VideoFile is not null && model.VideoFile.Length > 0)
        {
            if (!string.IsNullOrWhiteSpace(existingEpisode.VideoFileUrl))
            {
                await mediaStorageService.DeleteAsync(existingEpisode.VideoFileUrl);
            }

            await using var videoStream = model.VideoFile.OpenReadStream();
            existingEpisode.VideoFileUrl = await mediaStorageService.UploadVideoAsync(videoStream, model.VideoFile.FileName);
        }

        await episodeService.UpdateAsync(existingEpisode);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var episode = await episodeService.GetByIdAsync(id);
        return episode is null ? NotFound() : View(episode);
    }

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int episodeID)
    {
        var episode = await episodeService.GetByIdAsync(episodeID);
        if (episode is null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(episode.AudioFileUrl))
        {
            await mediaStorageService.DeleteAsync(episode.AudioFileUrl);
        }

        if (!string.IsNullOrWhiteSpace(episode.VideoFileUrl))
        {
            await mediaStorageService.DeleteAsync(episode.VideoFileUrl);
        }

        await episodeService.DeleteAsync(episodeID);
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int episodeID, int podcastID, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            TempData["CommentStatusType"] = "warning";
            TempData["CommentStatusMessage"] = "Comment text cannot be empty.";
            return RedirectToAction(nameof(Details), new { id = episodeID });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var userDisplayName = User.Identity?.Name
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? "User";
        var comment = new CommentItem
        {
            EpisodeID = episodeID.ToString(),
            PodcastID = podcastID.ToString(),
            UserID = userId,
            UserDisplayName = userDisplayName,
            Text = text,
            Timestamp = DateTime.UtcNow
        };

        try
        {
            await commentService.CreateAsync(comment);
            TempData["CommentStatusType"] = "success";
            TempData["CommentStatusMessage"] = "Comment posted successfully.";
        }
        catch
        {
            TempData["CommentStatusType"] = "danger";
            TempData["CommentStatusMessage"] = "Comment could not be posted. Please verify AWS DynamoDB credentials and try again.";
        }

        return RedirectToAction(nameof(Details), new { id = episodeID });
    }

    [Authorize]
    public async Task<IActionResult> EditComment(string episodeID, string commentID)
    {
        var comments = await commentService.GetByEpisodeIdAsync(episodeID);
        var comment = comments.FirstOrDefault(item => item.CommentID == commentID);
        if (comment is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (!CanCurrentUserEditComment(comment, currentUserId))
        {
            return Forbid();
        }

        return View(new CommentEditViewModel
        {
            EpisodeID = comment.EpisodeID,
            CommentID = comment.CommentID,
            PodcastID = comment.PodcastID,
            Text = comment.Text,
            Timestamp = comment.Timestamp
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditComment(CommentEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var comments = await commentService.GetByEpisodeIdAsync(model.EpisodeID);
        var existingComment = comments.FirstOrDefault(item => item.CommentID == model.CommentID);
        if (existingComment is null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (!CanCurrentUserEditComment(existingComment, currentUserId))
        {
            return Forbid();
        }

        existingComment.Text = model.Text;
        await commentService.UpdateAsync(existingComment);
        return RedirectToAction(nameof(Details), new { id = int.Parse(model.EpisodeID) });
    }

    private static bool CanCurrentUserEditComment(CommentItem comment, string currentUserId)
        => string.Equals(comment.UserID, currentUserId, StringComparison.OrdinalIgnoreCase)
           && comment.Timestamp.AddHours(24) >= DateTime.UtcNow;

    private async Task PopulateCommentDisplayNamesAsync(IReadOnlyList<CommentItem> comments)
    {
        var userIdsToResolve = comments
            .Where(comment => string.IsNullOrWhiteSpace(comment.UserDisplayName) && !string.IsNullOrWhiteSpace(comment.UserID))
            .Select(comment => comment.UserID)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (userIdsToResolve.Count == 0)
        {
            return;
        }

        var displayNameByUserId = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var userId in userIdsToResolve)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                continue;
            }

            var displayName = !string.IsNullOrWhiteSpace(user.UserName)
                ? user.UserName
                : user.Email ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(displayName))
            {
                displayNameByUserId[userId] = displayName;
            }
        }

        foreach (var comment in comments)
        {
            if (string.IsNullOrWhiteSpace(comment.UserDisplayName)
                && displayNameByUserId.TryGetValue(comment.UserID, out var displayName))
            {
                comment.UserDisplayName = displayName;
            }
        }
    }

    private bool CanCurrentUserViewUnapprovedEpisodes()
        => User.IsInRole("Podcaster") || User.IsInRole("Admin");
}