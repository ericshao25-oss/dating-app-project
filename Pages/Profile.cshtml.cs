using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyPersonalSite.Data;
using MyPersonalSite.Models;

namespace MyPersonalSite.Pages
{
    [Authorize]
    public class ProfileModel(MyDbContext db) : PageModel
    {
        private readonly MyDbContext _db = db;

        [BindProperty] public string ProfilePictureUrl { get; set; } = string.Empty;
        [BindProperty] public string Bio { get; set; } = string.Empty;
        [BindProperty] public int PromptOneSelection { get; set; }
        [BindProperty] public string PromptOneResponse { get; set; } = string.Empty;
        [BindProperty] public int PromptTwoSelection { get; set; }
        [BindProperty] public string PromptTwoResponse { get; set; } = string.Empty;
        [BindProperty] public int PromptThreeSelection { get; set; }
        [BindProperty] public string PromptThreeResponse { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var profile = await _db.UserProfiles.FindAsync(userId);

            if (profile == null) return RedirectToPage("/CreateProfile");

            ProfilePictureUrl    = profile.ProfilePictureUrl;
            Bio                  = profile.Bio;
            PromptOneSelection   = profile.PromptOneSelection;
            PromptOneResponse    = profile.PromptOneResponse;
            PromptTwoSelection   = profile.PromptTwoSelection;
            PromptTwoResponse    = profile.PromptTwoResponse;
            PromptThreeSelection = profile.PromptThreeSelection;
            PromptThreeResponse  = profile.PromptThreeResponse;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var hasDuplicatePrompts =
                PromptOneSelection == PromptTwoSelection ||
                PromptOneSelection == PromptThreeSelection ||
                PromptTwoSelection == PromptThreeSelection;

            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(ProfilePictureUrl) ||
                string.IsNullOrWhiteSpace(Bio) ||
                string.IsNullOrWhiteSpace(PromptOneResponse) ||
                string.IsNullOrWhiteSpace(PromptTwoResponse) ||
                string.IsNullOrWhiteSpace(PromptThreeResponse) ||
                hasDuplicatePrompts)
            {
                ModelState.AddModelError(string.Empty, hasDuplicatePrompts
                    ? "Please select three different prompts."
                    : "Please complete all fields before submitting.");
                return Page();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var profile = await _db.UserProfiles.FindAsync(userId);

            if (profile == null) return RedirectToPage("/CreateProfile");

            profile.ProfilePictureUrl    = ProfilePictureUrl;
            profile.Bio                  = Bio;
            profile.PromptOneSelection   = PromptOneSelection;
            profile.PromptOneResponse    = PromptOneResponse;
            profile.PromptTwoSelection   = PromptTwoSelection;
            profile.PromptTwoResponse    = PromptTwoResponse;
            profile.PromptThreeSelection = PromptThreeSelection;
            profile.PromptThreeResponse  = PromptThreeResponse;
            profile.UpdatedAt            = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return RedirectToPage("/Profile");
        }
    }
}
