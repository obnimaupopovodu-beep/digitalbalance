using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class ProgressAnalyzerService(AppDbContext dbContext)
{
    public async Task<DashboardSnapshot> BuildSnapshotAsync(int userId)
    {
        var profile = await dbContext.UserProfiles
            .Include(x => x.Achievements)
            .FirstAsync(x => x.Id == userId);

        var now = DateTime.UtcNow;
        var today = now.Date;
        var weekStart = today.AddDays(-6);

        var sessions = await dbContext.ActivitySessions
            .Where(x => x.UserProfileId == userId && x.EndedAtUtc >= weekStart)
            .OrderByDescending(x => x.EndedAtUtc)
            .ToListAsync();

        var todayUsage = sessions
            .Where(x => x.EndedAtUtc >= today)
            .Sum(x => x.DurationMinutes);

        var grouped = sessions
            .GroupBy(x => x.EndedAtUtc.Date)
            .ToDictionary(x => x.Key, x => x.Sum(y => y.DurationMinutes));

        var trackedDays = Enumerable.Range(0, 7)
            .Select(offset => weekStart.AddDays(offset))
            .ToList();

        var weeklyAverage = trackedDays.Count == 0
            ? 0
            : (int)Math.Round(trackedDays.Average(day => grouped.GetValueOrDefault(day, 0)));

        var cleanDays = trackedDays.Count(day => grouped.GetValueOrDefault(day, 0) <= profile.DailyLimitMinutes);
        var suggestion = await ResolveSuggestionTextAsync(userId);
        var plan = await new ScheduleBuilderService(dbContext).BuildAdaptivePlanAsync(userId);

        return new DashboardSnapshot
        {
            Profile = profile,
            TodayUsageMinutes = todayUsage,
            WeeklyAverageMinutes = weeklyAverage,
            CleanDays = cleanDays,
            ProgressPercent = profile.DailyLimitMinutes == 0
                ? 0
                : Math.Min(100, Math.Round((double)todayUsage / profile.DailyLimitMinutes * 100, 1)),
            CurrentSuggestion = suggestion,
            DailyPlan = plan,
            RecentSessions = sessions.Take(6).ToList()
        };
    }

    private async Task<string> ResolveSuggestionTextAsync(int userId)
    {
        _ = userId;
        var suggestion = await dbContext.AlternativeActivities
            .OrderBy(x => Math.Abs(x.StartHour - DateTime.Now.Hour))
            .FirstOrDefaultAsync();

        return suggestion is null
            ? "Сделайте короткую паузу без экрана."
            : $"{suggestion.Title}: {suggestion.Description}";
    }
}
