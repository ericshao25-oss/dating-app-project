using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;
using System.Security.Claims;

namespace MyPersonalSite.Controllers
{
    [ApiController]
    [Route("api/match")]
    [Authorize]
    public class MatchController(MyDbContext db) : ControllerBase
    {
        private readonly MyDbContext _db = db;

        [HttpPost("{matchId}/accept")]
        public async Task<IActionResult> Accept(Guid matchId)
        {
            //if authorized user, gets the match and updates status 
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var match = await _db.Matches.FindAsync(matchId);

            if (match == null) return NotFound();
            if (match.UserOneId != userId && match.UserTwoId != userId) return Forbid();

            var isUserOne = match.UserOneId == userId;

            //updates match status based on context
            var newStatus = (match.Status, isUserOne) switch
            {
                (MatchStatus.Pending, true)           => MatchStatus.UserOneAccepted,
                (MatchStatus.Pending, false)          => MatchStatus.UserTwoAccepted,
                (MatchStatus.UserTwoAccepted, true)   => MatchStatus.Active,
                (MatchStatus.UserOneAccepted, false)  => MatchStatus.Active,
                _ => (MatchStatus?)null
            };

            if(newStatus != null)
            {
                match.Status = newStatus.Value;
                await _db.SaveChangesAsync();
            }
            return Ok(new { status = match.Status.ToString() });
        }

        [HttpPost("{matchId}/decline")]
        public async Task<IActionResult> Decline(Guid matchId)
        {
            //if authorized user, gets the match and updates status to inactive
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var match = await _db.Matches.FindAsync(matchId);

            if (match == null) return NotFound();
            if (match.UserOneId != userId && match.UserTwoId != userId) return Forbid();

            match.Status = MatchStatus.Inactive;
            await _db.SaveChangesAsync();

            return Ok(new { status = match.Status.ToString() });
        }
    }
}
