using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public interface IPostRepository
    {
        Task<Post?> GetPostByIdAsync(int id);
        Task<List<Post>> GetAllPostsAsync();
        Task<List<Post>> GetPostsByUserIdAsync(string userId);
        Task AddPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(Post post);
        Task ToggleLikeAsync(int postId);
        Task AddCommentAsync(int postId, string content);
    }
}
