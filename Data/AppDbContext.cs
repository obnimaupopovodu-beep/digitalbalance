using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Data;

public sealed class AppDbContext : DbContext
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<ActivitySession> ActivitySessions => Set<ActivitySession>();
    public DbSet<AlternativeActivity> AlternativeActivities => Set<AlternativeActivity>();
    public DbSet<Achievement> Achievements => Set<Achievement>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = Path.Combine(ResolveWritableDataDirectory(), "digital-balance.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>()
            .HasMany(profile => profile.ActivitySessions)
            .WithOne(session => session.UserProfile)
            .HasForeignKey(session => session.UserProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserProfile>()
            .HasMany(profile => profile.Achievements)
            .WithOne(achievement => achievement.UserProfile)
            .HasForeignKey(achievement => achievement.UserProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ActivitySession>()
            .Property(session => session.Platform)
            .HasMaxLength(80);

        modelBuilder.Entity<AlternativeActivity>()
            .Property(activity => activity.Title)
            .HasMaxLength(120);
    }

    private static string ResolveWritableDataDirectory()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DigitalBalance"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".digitalbalance"),
            Path.Combine(AppContext.BaseDirectory, "AppData")
        };

        foreach (var candidate in candidates.Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            try
            {
                Directory.CreateDirectory(candidate);
                return candidate;
            }
            catch
            {
                // Try the next writable location.
            }
        }

        throw new InvalidOperationException("Не удалось выбрать каталог для локальной базы данных.");
    }
}
