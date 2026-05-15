using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class AccessControlService(
    AppDbContext dbContext,
    ScheduleBuilderService scheduleBuilder)
{
    public async Task<LimitAlert?> CheckLimitReachedAsync(int userId)
    {
        var profile = await dbContext.UserProfiles.FirstAsync(x => x.Id == userId);
        var today = DateTime.UtcNow.Date;
        var todayUsage = await dbContext.ActivitySessions
            .Where(x => x.UserProfileId == userId && x.EndedAtUtc >= today)
            .SumAsync(x => (int?)x.DurationMinutes) ?? 0;

        if (todayUsage < profile.DailyLimitMinutes)
        {
            return null;
        }

        var suggestion = await scheduleBuilder.GetCurrentSuggestionAsync(userId);
        return new LimitAlert
        {
            Title = "Дневной лимит достигнут",
            Message = $"Сегодня уже использовано {todayUsage} мин. при лимите {profile.DailyLimitMinutes} мин.",
            Suggestion = suggestion?.Title ?? "Прогулка без телефона",
            RewardCoins = 10
        };
    }

    public async Task AcceptSuggestionAsync(int userId, LimitAlert alert)
    {
        var profile = await dbContext.UserProfiles
            .Include(x => x.Achievements)
            .FirstAsync(x => x.Id == userId);

        profile.CoinsBalance += alert.RewardCoins;
        profile.Achievements.Add(new Achievement
        {
            UserProfileId = userId,
            Type = "DailyLimit",
            CoinsAwarded = alert.RewardCoins,
            Description = $"Пользователь принял альтернативу: {alert.Suggestion}",
            EarnedAtUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> RedeemSkipAsync(int userId)
    {
        var profile = await dbContext.UserProfiles.FirstAsync(x => x.Id == userId);
        if (profile.CoinsBalance < 30)
        {
            return false;
        }

        profile.CoinsBalance -= 30;
        profile.DailyLimitMinutes += 15;
        await dbContext.SaveChangesAsync();
        return true;
    }
}
