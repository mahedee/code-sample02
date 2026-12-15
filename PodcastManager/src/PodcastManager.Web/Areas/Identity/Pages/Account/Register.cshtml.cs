// Author: Mahedee Hasan
// Description: Identity registration page model with role selection for Podcaster/Listener/Viewer/Admin.

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PodcastManager.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class RegisterModel(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<RegisterModel> logger) : PageModel
{
    private static readonly string[] SelectableRoles = ["Listener", "Viewer", "Podcaster", "Admin"];

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; } = [];

    public IEnumerable<SelectListItem> AvailableRoles =>
        SelectableRoles.Select(role => new SelectListItem(role, role));

    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        Input ??= new InputModel();
        Input.Role = "Listener";
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        if (!SelectableRoles.Contains(Input.Role))
        {
            ModelState.AddModelError(string.Empty, "Invalid role selected.");
        }

        if (string.Equals(Input.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
            !IsAllowedAdminEmail(Input.Email))
        {
            ModelState.AddModelError(string.Empty, "Admin role is restricted. Contact your instructor/admin.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = CreateUser();
        await userManager.SetUserNameAsync(user, Input.Email);
        await userManager.SetEmailAsync(user, Input.Email);

        var createResult = await userManager.CreateAsync(user, Input.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        if (!await roleManager.RoleExistsAsync(Input.Role))
        {
            await roleManager.CreateAsync(new IdentityRole(Input.Role));
        }

        var roleResult = await userManager.AddToRoleAsync(user, Input.Role);
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await userManager.DeleteAsync(user);
            return Page();
        }

        logger.LogInformation("User created a new account with role {Role}.", Input.Role);

        if (userManager.Options.SignIn.RequireConfirmedAccount)
        {
            return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(returnUrl);
    }

    private bool IsAllowedAdminEmail(string email)
    {
        var allowedAdminEmails = configuration.GetSection("RoleBootstrap:AdminEmails").Get<string[]>() ?? [];
        return allowedAdminEmails.Any(allowedEmail =>
            string.Equals(allowedEmail, email, StringComparison.OrdinalIgnoreCase));
    }

    private static IdentityUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<IdentityUser>();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'.", ex);
        }
    }

    public sealed class InputModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = "Listener";
    }
}
