using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;
using System.Security.Claims;

namespace MyPersonalSite.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly MyDbContext _db;

        public ChatHub(MyDbContext db)
        {
            _db = db;
        }

        public async Task JoinMatchChat(Guid matchId)
        {
            //adds caller to signalr group if they are a participant in the match
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                throw new HubException("Not authenticated.");
            }

            var match = await _db.Matches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
            {
                throw new HubException("Match not found.");
            }

            if (match.UserOneId != userId && match.UserTwoId != userId)
            {
                throw new HubException("You are not a participant in this match.");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, matchId.ToString());
        }

        public async Task SendMessage(Guid matchId, string content)
        {
            //saves message to database and sends to other participant if sender is valid
            var senderId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (senderId == null)
            {
                throw new HubException("Not authenticated.");
            }

            var match = await _db.Matches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null)
            {
                throw new HubException("Match not found.");
            }

            if (match.UserOneId != senderId && match.UserTwoId != senderId)
            {
                throw new HubException("You are not a participant in this match.");
            }

            var receiverId = match.UserOneId == senderId ? match.UserTwoId : match.UserOneId;

            var message = new ChatMessage
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = receiverId,
                MatchId = matchId,
                Content = content,
                CreatedAt = DateTime.UtcNow,
            };

            _db.ChatMessages.Add(message);
            await _db.SaveChangesAsync();

            await Clients.Group(matchId.ToString()).SendAsync("ReceiveMessage", new
            {
                id = message.Id,
                senderId = message.SenderId,
                receiverId = message.ReceiverId,
                matchId = message.MatchId,
                content = message.Content,
                createdAt = message.CreatedAt,
            });
        }
    }
}
