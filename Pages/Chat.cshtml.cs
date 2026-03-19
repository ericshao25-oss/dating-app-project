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
    public class ChatModel(MyDbContext db) : PageModel
    {
        private readonly MyDbContext _db = db;

        public string CurrentUserId { get; private set; } = string.Empty;
        public string? MatchId { get; private set; }

        public async Task<IActionResult> OnGetAsync()
        {
            CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var activeMatch = await _db.Matches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Status == MatchStatus.Active &&
                    (m.UserOneId == CurrentUserId || m.UserTwoId == CurrentUserId));

            MatchId = activeMatch?.Id.ToString();

            return Page();
        }
    }
}
