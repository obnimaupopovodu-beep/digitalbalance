using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class AppBootstrapper(
    AppDbContext dbContext,
    UserProfileService userProfileService,
    ScheduleBuilderService scheduleBuilder)
{
    public async Task InitializeAsync()
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (!await dbContext.AlternativeActivities.AnyAsync())
        {
            dbContext.AlternativeActivities.AddRange(
                new AlternativeActivity
                {
                    Title = "Утренняя зарядка",
                    Description = "7 минут мягкой разминки вместо ленты новостей.",
                    StartHour = 7,
                    EndHour = 10,
                    Category = "Физическая активность"
                },
                new AlternativeActivity
                {
                    Title = "Прогулка без телефона",
                    Description = "Короткая прогулка на свежем воздухе для переключения внимания.",
                    StartHour = 11,
                    EndHour = 18,
                    Category = "Детокс"
                },
                new AlternativeActivity
                {
                    Title = "Чтение 15 минут",
                    Description = "Небольшой блок чтения или конспектирования.",
                    StartHour = 18,
                    EndHour = 23,
                    Category = "Развитие"
                },
                new AlternativeActivity
                {
                    Title = "Разговор с близким человеком",
                    Description = "Живое общение вместо повторной проверки уведомлений.",
                    StartHour = 19,
                    EndHour = 23,
                    Category = "Социальная поддержка"
                });

            await dbContext.SaveChangesAsync();
        }

        var profile = await userProfileService.GetOrCreatePrimaryProfileAsync();

        if (!await dbContext.ActivitySessions.AnyAsync())
        {
            await SeedSessionsAsync(profile.Id);
        }

        await scheduleBuilder.BuildAdaptivePlanAsync(profile.Id);
    }

    private async Task SeedSessionsAsync(int userId)
    {
        var sessions = new[]
        {
            CreateSession(userId, DateTime.UtcNow.AddHours(-2), 20, "Instagram"),
            CreateSession(userId, DateTime.UtcNow.AddHours(-5), 15, "Telegram Channels"),
            CreateSession(userId, DateTime.UtcNow.AddDays(-1).AddHours(-3), 80, "TikTok"),
            CreateSession(userId, DateTime.UtcNow.AddDays(-2).AddHours(-4), 95, "YouTube Shorts"),
            CreateSession(userId, DateTime.UtcNow.AddDays(-3).AddHours(-2), 60, "VK")
        };

        dbContext.ActivitySessions.AddRange(sessions);
        await dbContext.SaveChangesAsync();
    }

    private static ActivitySession CreateSession(int userId, DateTime endUtc, int minutes, string platform)
        => new()
        {
            UserProfileId = userId,
            Platform = platform,
            DurationMinutes = minutes,
            EndedAtUtc = endUtc,
            StartedAtUtc = endUtc.AddMinutes(-minutes)
        };
}
