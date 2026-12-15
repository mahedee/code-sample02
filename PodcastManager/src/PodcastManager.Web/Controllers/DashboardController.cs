// Author: Mahedee Hasan
// Description: Admin and podcaster analytics dashboard controller.
using PodcastManager.Web.Services;
using PodcastManager.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PodcastManager.Web.Controllers;

[Authorize(Roles = "Podcaster,Admin")]
public sealed class DashboardController(IAnalyticsService analyticsService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var mostPopularEpisodes = await analyticsService.GetMostPopularEpisodesAsync(5);
        var mostRecentEpisodes = await analyticsService.GetMostRecentEpisodesAsync(5);
        var episodeStatsFromDynamoDb = await analyticsService.GetEpisodeStatsFromDynamoDbAsync(5);

        var model = new DashboardViewModel
        {
            PodcastCount = await analyticsService.GetPodcastCountAsync(),
            EpisodeCount = await analyticsService.GetEpisodeCountAsync(),
            SubscriptionCount = await analyticsService.GetSubscriptionCountAsync(),
            TotalCommentCount = await analyticsService.GetTotalCommentCountAsync(),
            MostPopularEpisodes = mostPopularEpisodes,
            MostRecentEpisodes = mostRecentEpisodes,
            EpisodeStatsFromDynamoDb = episodeStatsFromDynamoDb
        };

        return View(model);
    }
}