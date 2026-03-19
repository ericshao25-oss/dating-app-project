namespace MyPersonalSite.Models
{
    public class UserProfile
    {
        public string UserId { get; set; } = null!;
        public string Bio { get; set; } = null!;
        public string ProfilePictureUrl { get; set; } = null!;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int PromptOneSelection { get; set; }
        public int PromptTwoSelection { get; set; }
        public int PromptThreeSelection { get; set; }
        public string PromptOneResponse { get; set; } = null!;
        public string PromptTwoResponse { get; set; } = null!;
        public string PromptThreeResponse { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
