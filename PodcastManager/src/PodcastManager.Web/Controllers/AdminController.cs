// Author: Mahedee Hasan
// Description: Admin panel controller for user role management and episode approvals.
using PodcastManager.Web.Models;
using PodcastManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PodcastManager.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(UserManager<IdentityUser> userManager, IEpisodeService episodeService) : Controller
{
    private static readonly string[] SupportedRoles = ["Listener", "Viewer", "Podcaster", "Admin"];

    public async Task<IActionResult> Index()
    {
        var users = new List<AdminUserSummaryViewModel>();
        foreach (var user in userManager.Users.OrderBy(item => item.Email))
        {
            var roles = await userManager.GetRolesAsync(user);
            users.Add(new AdminUserSummaryViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "(unknown)",
                CurrentRole = roles.FirstOrDefault() ?? "(none)"
            });
        }

        var pendingEpisodes = (await episodeService.GetMostRecentAsync(200))
            .Where(episode => !episode.IsApproved)
            .ToList();

        var model = new AdminPanelViewModel
        {
            Users = users,
            PendingEpisodes = pendingEpisodes
        };

        ViewBag.SupportedRoles = SupportedRoles;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRole(string userId, string role)
    {
        if (string.IsNullOrWhiteSpace(userId) || !SupportedRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            TempData["AdminStatusType"] = "danger";
            TempData["AdminStatusMessage"] = "Invalid user role update request.";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            TempData["AdminStatusType"] = "danger";
            TempData["AdminStatusMessage"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var toRemove = existingRoles.Where(existingRole => !string.Equals(existingRole, role, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (toRemove.Length > 0)
        {
            await userManager.RemoveFromRolesAsync(user, toRemove);
        }

        if (!existingRoles.Any(existingRole => string.Equals(existingRole, role, StringComparison.OrdinalIgnoreCase)))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        TempData["AdminStatusType"] = "success";
        TempData["AdminStatusMessage"] = $"Updated role for {user.Email} to {role}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveEpisode(int episodeId)
    {
        var episode = await episodeService.GetByIdAsync(episodeId);
        if (episode is null)
        {
            TempData["AdminStatusType"] = "danger";
            TempData["AdminStatusMessage"] = "Episode not found.";
            return RedirectToAction(nameof(Index));
        }

        if (!episode.IsApproved)
        {
            episode.IsApproved = true;
            await episodeService.UpdateAsync(episode);
        }

        TempData["AdminStatusType"] = "success";
        TempData["AdminStatusMessage"] = $"Approved episode '{episode.Title}'.";
        return RedirectToAction(nameof(Index));
    }
}
