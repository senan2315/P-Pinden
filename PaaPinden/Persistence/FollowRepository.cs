using PaaPinden.Data;
using PaaPinden.Models;
using Microsoft.EntityFrameworkCore;

namespace PaaPinden.Persistence
{
    public class FollowRepository : IFollowRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public FollowRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<bool> IsFollowingAsync(string followerId, string followingId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Follow.AnyAsync(f => f.FollowerID == followerId && f.FollowingID == followingId);
        }

        public async Task FollowAsync(string followerId, string followingId)
        {
            if (followerId == followingId) return;
            await using var context = await _contextFactory.CreateDbContextAsync();
            if (await context.Follow.AnyAsync(f => f.FollowerID == followerId && f.FollowingID == followingId)) return;
            context.Follow.Add(new Follow { FollowerID = followerId, FollowingID = followingId });
            await context.SaveChangesAsync();
        }

        public async Task UnfollowAsync(string followerId, string followingId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var follow = await context.Follow.FirstOrDefaultAsync(f => f.FollowerID == followerId && f.FollowingID == followingId);
            if (follow is null) return;
            context.Follow.Remove(follow);
            await context.SaveChangesAsync();
        }

        public async Task<int> CountFollowersAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Follow.CountAsync(f => f.FollowingID == userId);
        }

        public async Task<int> CountFollowingAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Follow.CountAsync(f => f.FollowerID == userId);
        }

        public async Task<List<ApplicationUser>> GetFollowersAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Follow.Where(f => f.FollowingID == userId)
                .Select(f => f.Follower).ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetFollowingAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Follow.Where(f => f.FollowerID == userId)
                .Select(f => f.Following).ToListAsync();
        }
    }
}
