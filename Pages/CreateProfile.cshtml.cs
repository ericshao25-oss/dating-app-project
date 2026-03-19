using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;

namespace MyPersonalSite.Pages
{
    public class CreateProfileModel(MyDbContext db) : PageModel
    {
        private readonly MyDbContext _db = db;

        [BindProperty]
        public string ProfilePictureUrl { get; set; } = string.Empty;

        [BindProperty]
        public string Bio { get; set; } = string.Empty;

        [BindProperty]
        public int PromptOneSelection { get; set; }
        [BindProperty]
        public string PromptOneResponse { get; set; } = string.Empty;

        [BindProperty]
        public int PromptTwoSelection { get; set; }
        [BindProperty]
        public string PromptTwoResponse { get; set; } = string.Empty;

        [BindProperty]
        public int PromptThreeSelection { get; set; }
        [BindProperty]
        public string PromptThreeResponse { get; set; } = string.Empty;

        //TO-DO: this should live in a database table so it can be updated easily
        public static readonly string[] Prompts =
        [
            "The way to my heart is...",
            "My biggest passion in life is...",
            "A perfect day for me looks like...",
            "I'm looking for someone who...",
            "My friends would describe me as...",
            "The most spontaneous thing I've ever done is...",
            "My love language is...",
            "I geek out on...",
            "Two truths and a lie...",
            "A non-negotiable in my life is...",
            "My ideal weekend involves...",
            "Something I'm weirdly passionate about is...",
            "Something I'm proud of is...",
            "My guilty pleasure is...",
            "The best piece of advice I've ever received is..."
        ];

        public async Task OnGetAsync()
        {
            await CreateUserAsync();
        }

        private async Task CreateUserAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null) return;

            var alreadyExists = await _db.Users.AnyAsync(u => u.UserId == userId);
            if (alreadyExists) return;

            var user = new User
            {
                UserId = userId,
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty,
                DisplayName = User.FindFirst("name")?.Value ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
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

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var profile = new UserProfile
            {
                UserId = userId!,
                ProfilePictureUrl = ProfilePictureUrl,
                Bio = Bio,
                PromptOneSelection = PromptOneSelection,
                PromptOneResponse = PromptOneResponse,
                PromptTwoSelection = PromptTwoSelection,
                PromptTwoResponse = PromptTwoResponse,
                PromptThreeSelection = PromptThreeSelection,
                PromptThreeResponse = PromptThreeResponse,
                UpdatedAt = DateTime.UtcNow
            };

            _db.UserProfiles.Add(profile);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
