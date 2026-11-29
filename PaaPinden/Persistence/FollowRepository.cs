using PaaPinden.Data;
using PaaPinden.Models;
using Microsoft.EntityFrameworkCore;

namespace PaaPinden.Persistence
{
    public class FollowRepository : IFollowRepository
    {
        private readonly ApplicationDbContext _context;

        public FollowRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<bool> IsFollowingAsync(string followerId, string followingId) =>
            _context.Follow.AnyAsync(f => f.FollowerID == followerId && f.FollowingID == followingId);

        public async Task FollowAsync(string followerId, string followingId)
        {
            if (followerId == followingId) return;
            if (await IsFollowingAsync(followerId, followingId)) return;

            _context.Follow.Add(new Follow { FollowerID = followerId, FollowingID = followingId });
            await _context.SaveChangesAsync();
        }

        public async Task UnfollowAsync(string followerId, string followingId)
        {
            var follow = await _context.Follow
                .FirstOrDefaultAsync(f => f.FollowerID == followerId && f.FollowingID == followingId);
            if (follow is null) return;

            _context.Follow.Remove(follow);
            await _context.SaveChangesAsync();
        }

        public Task<int> CountFollowersAsync(string userId) =>
            _context.Follow.CountAsync(f => f.FollowingID == userId);

        public Task<int> CountFollowingAsync(string userId) =>
            _context.Follow.CountAsync(f => f.FollowerID == userId);

        public Task<List<ApplicationUser>> GetFollowersAsync(string userId) =>
            _context.Follow.Where(f => f.FollowingID == userId)
                .Select(f => f.Follower).ToListAsync();

        public Task<List<ApplicationUser>> GetFollowingAsync(string userId) =>
            _context.Follow.Where(f => f.FollowerID == userId)
                .Select(f => f.Following).ToListAsync();
    }

}
