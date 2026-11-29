using PaaPinden.Data;

namespace PaaPinden.Persistence
{
    public interface IFollowRepository
    {
        Task<bool> IsFollowingAsync(string followerId, string followingId);
        Task FollowAsync(string followerId, string followingId);
        Task UnfollowAsync(string followerId, string followingId);
        Task<int> CountFollowersAsync(string userId);
        Task<int> CountFollowingAsync(string userId);
        Task<List<ApplicationUser>> GetFollowersAsync(string userId);
        Task<List<ApplicationUser>> GetFollowingAsync(string userId);
    }
}
