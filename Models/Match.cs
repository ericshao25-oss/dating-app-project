namespace MyPersonalSite.Models
{
    public class Match
    {
        public Guid Id { get; set; }
        public string UserOneId { get; set; } = null!;
        public string UserTwoId { get; set; } = null!;
        public MatchStatus Status { get; set; } = MatchStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User UserOne { get; set; } = null!;
        public User UserTwo { get; set; } = null!;
        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
