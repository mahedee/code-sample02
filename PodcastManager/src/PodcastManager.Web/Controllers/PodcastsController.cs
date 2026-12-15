// Author: Mahedee Hasan
// Description: MVC controller that provides podcast list and CRUD pages.
using System.Security.Claims;
using PodcastManager.Web.Models;
using PodcastManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PodcastManager.Web.Controllers;

public sealed class PodcastsController(IPodcastService podcastService, IEpisodeService episodeService, ISubscriptionService subscriptionService) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
        => View(await podcastService.GetAllAsync());

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var podcast = await podcastService.GetByIdAsync(id);
        if (podcast is null)
        {
            return NotFound();
        }

        var episodes = await episodeService.GetByPodcastIdAsync(id);
        if (!CanCurrentUserViewUnapprovedEpisodes())
        {
            episodes = episodes.Where(episode => episode.IsApproved).ToList();
        }

        var subscriptions = await subscriptionService.GetByPodcastIdAsync(id);
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        return View(new PodcastDetailsViewModel
        {
            Podcast = podcast,
            Episodes = episodes,
            SubscriberCount = subscriptions.Count,
            IsSubscribed = !string.IsNullOrWhiteSpace(currentUserId)
                && subscriptions.Any(subscription => string.Equals(subscription.UserID, currentUserId, StringComparison.OrdinalIgnoreCase))
        });
    }

    [Authorize(Roles = "Listener,Viewer,Podcaster,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(int podcastId)
    {
        var podcast = await podcastService.GetByIdAsync(podcastId);
        if (podcast is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var subscriptions = await subscriptionService.GetByPodcastIdAsync(podcastId);
        var alreadySubscribed = subscriptions.Any(subscription => string.Equals(subscription.UserID, userId, StringComparison.OrdinalIgnoreCase));
        if (alreadySubscribed)
        {
            TempData["SubscriptionStatusType"] = "info";
            TempData["SubscriptionStatusMessage"] = "You are already subscribed to this podcast.";
            return RedirectToAction(nameof(Details), new { id = podcastId });
        }

        await subscriptionService.CreateAsync(new Subscription
        {
            UserID = userId,
            PodcastID = podcastId,
            SubscribedDate = DateTime.UtcNow
        });

        TempData["SubscriptionStatusType"] = "success";
        TempData["SubscriptionStatusMessage"] = "Subscription added successfully.";
        return RedirectToAction(nameof(Details), new { id = podcastId });
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public IActionResult Create()
        => View(new PodcastFormViewModel { CreatedDate = DateTime.UtcNow });

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PodcastFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        await podcastService.CreateAsync(new Podcast
        {
            Title = model.Title,
            Description = model.Description,
            CreatorID = userId,
            CreatedDate = model.CreatedDate == default ? DateTime.UtcNow : model.CreatedDate
        });

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var podcast = await podcastService.GetByIdAsync(id);
        return podcast is null
            ? NotFound()
            : View(new PodcastFormViewModel
            {
                PodcastID = podcast.PodcastID,
                Title = podcast.Title,
                Description = podcast.Description,
                CreatedDate = podcast.CreatedDate
            });
    }

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PodcastFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var podcast = await podcastService.GetByIdAsync(model.PodcastID);
        if (podcast is null)
        {
            return NotFound();
        }

        podcast.Title = model.Title;
        podcast.Description = model.Description;
        podcast.CreatedDate = model.CreatedDate;

        await podcastService.UpdateAsync(podcast);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Podcaster,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var podcast = await podcastService.GetByIdAsync(id);
        return podcast is null ? NotFound() : View(podcast);
    }

    [Authorize(Roles = "Podcaster,Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await podcastService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private bool CanCurrentUserViewUnapprovedEpisodes()
        => User.IsInRole("Podcaster") || User.IsInRole("Admin");
}