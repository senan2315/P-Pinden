using PaaPinden.Data;
using Microsoft.EntityFrameworkCore;

namespace PaaPinden.Persistence
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public ProfileRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<ApplicationUser?> GetProfileByIdAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<ApplicationUser>> GetAllProfilesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Users.ToListAsync();
        }

        public async Task UpdateProfileAsync(ApplicationUser user)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var existingUser = await context.Users
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            if (existingUser == null)
            {
                throw new InvalidOperationException("Profilen findes ikke.");
            }

            // Opdater brugerens profil
            existingUser.DisplayName = user.DisplayName;
            existingUser.Bio = user.Bio;
            existingUser.ProfilePicture = user.ProfilePicture;

            await context.SaveChangesAsync();
        }
    }
}
