using DigitalBalance.Data;
using DigitalBalance.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBalance.Services;

public sealed class UserProfileService(AppDbContext dbContext)
{
    public async Task<UserProfile> GetOrCreatePrimaryProfileAsync()
    {
        var profile = await dbContext.UserProfiles
            .Include(x => x.ActivitySessions)
            .Include(x => x.Achievements)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync();

        if (profile is not null)
        {
            return profile;
        }

        profile = new UserProfile();
        dbContext.UserProfiles.Add(profile);
        await dbContext.SaveChangesAsync();
        return profile;
    }

    public async Task UpdateProfileAsync(UserProfile profile)
    {
        dbContext.UserProfiles.Update(profile);
        await dbContext.SaveChangesAsync();
    }
}
