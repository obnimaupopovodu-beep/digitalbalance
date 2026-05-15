namespace DigitalBalance.Models;

public sealed class Achievement
{
    public int Id { get; set; }
    public int UserProfileId { get; set; }
    public UserProfile? UserProfile { get; set; }
    public string Type { get; set; } = "DailyLimit";
    public int CoinsAwarded { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime EarnedAtUtc { get; set; } = DateTime.UtcNow;
}
