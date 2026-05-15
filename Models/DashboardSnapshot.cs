namespace DigitalBalance.Models;

public sealed class DashboardSnapshot
{
    public required UserProfile Profile { get; init; }
    public int TodayUsageMinutes { get; init; }
    public int WeeklyAverageMinutes { get; init; }
    public int CleanDays { get; init; }
    public double ProgressPercent { get; init; }
    public string CurrentSuggestion { get; init; } = string.Empty;
    public IReadOnlyList<string> DailyPlan { get; init; } = [];
    public IReadOnlyList<ActivitySession> RecentSessions { get; init; } = [];
}
