using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class UsageTrackerService(AppDbContext dbContext)
{
    public async Task<ActivitySession> LogUsageAsync(int userId, int minutes, string platform)
    {
        var now = DateTime.UtcNow;
        var session = new ActivitySession
        {
            UserProfileId = userId,
            DurationMinutes = minutes,
            Platform = platform,
            StartedAtUtc = now.AddMinutes(-minutes),
            EndedAtUtc = now
        };

        dbContext.ActivitySessions.Add(session);
        await dbContext.SaveChangesAsync();
        return session;
    }

    public async Task<int> GetTodayUsageAsync(int userId)
    {
        var today = DateTime.UtcNow.Date;
        return await dbContext.ActivitySessions
            .Where(x => x.UserProfileId == userId && x.EndedAtUtc >= today)
            .SumAsync(x => (int?)x.DurationMinutes) ?? 0;
    }

    public async Task ResetTodayAsync(int userId)
    {
        var today = DateTime.UtcNow.Date;
        var sessions = await dbContext.ActivitySessions
            .Where(x => x.UserProfileId == userId && x.EndedAtUtc >= today)
            .ToListAsync();

        dbContext.ActivitySessions.RemoveRange(sessions);
        await dbContext.SaveChangesAsync();
    }
}
