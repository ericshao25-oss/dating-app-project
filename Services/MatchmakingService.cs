using Microsoft.EntityFrameworkCore;
using MyPersonalSite.Data;
using MyPersonalSite.Models;

namespace MyPersonalSite.Services
{
    public class MatchmakingService(IServiceScopeFactory scopeFactory) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                //Calculates delay until next midnight, waits, then runs matching, then repeats

                var now = DateTime.Now;
                var nextRunTime = now.Date.AddDays(1); 
                var delay = nextRunTime - now;

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break; 
                }

                await RunAsync();
            }
        }

        public async Task RunAsync()
        {
            //sets all pending matches to inactive, finds all users not in active
            //matches, randomly pairs them up, and creates new pending matches

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();

            var pendingMatches = await db.Matches
                .Where(m => m.Status == MatchStatus.Pending)
                .ToListAsync();

            foreach (var match in pendingMatches)
                match.Status = MatchStatus.Inactive;

            await db.SaveChangesAsync();

            var busyUserIds = await db.Matches
                .Where(m => m.Status == MatchStatus.Active)
                .SelectMany(m => new[] { m.UserOneId, m.UserTwoId })
                .Distinct()
                .ToListAsync();

            var availableUsers = await db.Users
                .Include(u => u.Profile)
                .Where(u => u.Profile != null && !busyUserIds.Contains(u.UserId))
                .ToListAsync();

            availableUsers = availableUsers.OrderBy(_ => Guid.NewGuid()).ToList();

            //TO-DO: inefficient, implement in-memory cache of historical matches to avoid loading entire history every time
            var historicalMatches = await db.Matches
                .Select(m => new { m.UserOneId, m.UserTwoId })
                .ToListAsync();

            bool HaveMatchedBefore(string a, string b) =>
                historicalMatches.Any(m =>
                    (m.UserOneId == a && m.UserTwoId == b) ||
                    (m.UserOneId == b && m.UserTwoId == a));

            var paired = new HashSet<string>();
            var newMatches = new List<Match>();

            for (int i = 0; i < availableUsers.Count - 1; i++)
            {
                var user = availableUsers[i];
                if (paired.Contains(user.UserId)) continue;

                for (int j = i + 1; j < availableUsers.Count; j++)
                {
                    var candidate = availableUsers[j];
                    if (paired.Contains(candidate.UserId)) continue;
                    if (HaveMatchedBefore(user.UserId, candidate.UserId)) continue;

                    newMatches.Add(new Match
                    {
                        Id = Guid.NewGuid(),
                        UserOneId = user.UserId,
                        UserTwoId = candidate.UserId,
                        Status = MatchStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });

                    paired.Add(user.UserId);
                    paired.Add(candidate.UserId);
                    break;
                }
            }

            db.Matches.AddRange(newMatches);
            await db.SaveChangesAsync();
        }
    }
}
