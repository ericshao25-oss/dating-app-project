using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;
using System.Security.Claims;

namespace MyPersonalSite.Pages
{
    [Authorize]
    public class YourDailyModel(MyDbContext db) : PageModel
    {
        private readonly MyDbContext _db = db;

        public Match? CurrentMatch { get; private set; }
        public User? DailyUser { get; private set; }
        public UserProfile? DailyProfile { get; private set; }
        public bool CurrentUserIsOne { get; private set; }
        public bool HasCurrentUserAccepted { get; private set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var match = await _db.Matches
                .Include(m => m.UserOne).ThenInclude(u => u.Profile)
                .Include(m => m.UserTwo).ThenInclude(u => u.Profile)
                .FirstOrDefaultAsync(m =>
                    (m.Status == MatchStatus.Pending ||
                     m.Status == MatchStatus.UserOneAccepted ||
                     m.Status == MatchStatus.UserTwoAccepted ||
                     m.Status == MatchStatus.Active) &&
                    (m.UserOneId == currentUserId || m.UserTwoId == currentUserId));

            if (match != null)
            {
                CurrentMatch = match;
                CurrentUserIsOne = match.UserOneId == currentUserId;
                DailyUser = CurrentUserIsOne ? match.UserTwo : match.UserOne;
                DailyProfile = DailyUser?.Profile;

                HasCurrentUserAccepted =
                    (CurrentUserIsOne && match.Status == MatchStatus.UserOneAccepted) ||
                    (!CurrentUserIsOne && match.Status == MatchStatus.UserTwoAccepted);
            }

            return Page();
        }
    }
}
