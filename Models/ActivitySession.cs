namespace DigitalBalance.Models;

public sealed class ActivitySession
{
    public int Id { get; set; }
    public int UserProfileId { get; set; }
    public UserProfile? UserProfile { get; set; }
    public string Platform { get; set; } = "Instagram";
    public int DurationMinutes { get; set; }
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime EndedAtUtc { get; set; } = DateTime.UtcNow;
}
