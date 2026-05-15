using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class ScheduleBuilderService(AppDbContext dbContext)
{
    public async Task<IReadOnlyList<string>> BuildAdaptivePlanAsync(int userId)
    {
        var profile = await dbContext.UserProfiles.FirstAsync(x => x.Id == userId);
        var preferences = profile.PreferredActivities
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.ToLowerInvariant())
            .ToArray();

        var activities = await dbContext.AlternativeActivities
            .OrderBy(x => x.StartHour)
            .ToListAsync();

        var personalized = activities
            .OrderByDescending(activity => preferences.Any(pref =>
                activity.Title.ToLowerInvariant().Contains(pref) ||
                activity.Description.ToLowerInvariant().Contains(pref) ||
                activity.Category.ToLowerInvariant().Contains(pref)))
            .ThenBy(activity => activity.StartHour)
            .Take(3)
            .Select(activity => $"{activity.StartHour:00}:00-{activity.EndHour:00}:00 • {activity.Title}")
            .ToList();

        return personalized;
    }

    public async Task<AlternativeActivity?> GetCurrentSuggestionAsync(int userId)
    {
        _ = userId;
        var hour = DateTime.Now.Hour;

        var exactMatch = await dbContext.AlternativeActivities
            .OrderBy(x => x.StartHour)
            .FirstOrDefaultAsync(x => x.StartHour <= hour && x.EndHour > hour);

        return exactMatch ?? await dbContext.AlternativeActivities.OrderBy(x => x.Id).FirstOrDefaultAsync();
    }
}
