namespace MyPersonalSite.Models
{
    public class User
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public UserProfile? Profile { get; set; }
    }
}
