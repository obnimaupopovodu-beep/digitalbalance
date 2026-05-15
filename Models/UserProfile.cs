namespace DigitalBalance.Models;

public sealed class UserProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = "Пользователь";
    public int DependencyLevel { get; set; } = 3;
    public int DailyLimitMinutes { get; set; } = 120;
    public int TargetLimitMinutes { get; set; } = 60;
    public string AllowedWindow { get; set; } = "18:00-20:00";
    public string RestDays { get; set; } = "Суббота";
    public string PreferredActivities { get; set; } = "Чтение, прогулка, зарядка";
    public int CoinsBalance { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<ActivitySession> ActivitySessions { get; set; } = [];
    public List<Achievement> Achievements { get; set; } = [];
}
