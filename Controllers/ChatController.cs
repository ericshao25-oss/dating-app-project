using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;
using System.Security.Claims;

namespace MyPersonalSite.Controllers
{
    [ApiController]
    [Route("api/chat")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly MyDbContext _db;

        public ChatController(MyDbContext db)
        {
            _db = db;
        }

        [HttpGet("{matchId:guid}")]
        public async Task<IActionResult> GetChatHistory(Guid matchId)
        {
            //if authorized user, gets the match and returns last 50 messages sent
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var match = await _db.Matches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
            {
                return NotFound();
            }

            if (match.UserOneId != userId && match.UserTwoId != userId)
            {
                return Forbid();
            }

            var messages = await _db.ChatMessages
                .AsNoTracking()
                .Where(m => m.MatchId == matchId)
                .OrderByDescending(m => m.CreatedAt)
                .Take(50)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new ChatMessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    Content = m.Content,
                    CreatedAt = m.CreatedAt,
                })
                .ToListAsync();

            return Ok(messages);
        }
    }
}
