using PaaPinden.Models;
using PaaPinden.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;

namespace PaaPinden.Persistence
{
    public class PostRepository : IPostRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostRepository(IDbContextFactory<ApplicationDbContext> contextFactory,
            AuthenticationStateProvider authenticationStateProvider, UserManager<ApplicationUser> userManager)
        {
            _contextFactory = contextFactory;
            _authenticationStateProvider = authenticationStateProvider;
            _userManager = userManager;
        }

        // Hent brugerens ID fra login, ikke fra formularen.
        private async Task<string> GetCurrentUserIdAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var userId = _userManager.GetUserId(authState.User);
            if (authState.User.Identity?.IsAuthenticated != true || userId == null)
                throw new UnauthorizedAccessException("Du skal være logget ind.");
            return userId;
        }

        public async Task AddPostAsync(Post post)
        {
            var userId = await GetCurrentUserIdAsync();
            await using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.Users.FindAsync(userId);
            if (user == null) throw new InvalidOperationException("Brugeren findes ikke.");
            if (string.IsNullOrWhiteSpace(post.Title) || string.IsNullOrWhiteSpace(post.Content))
                throw new InvalidOperationException("Titel og indhold skal udfyldes.");

            post.ApplicationUserID = userId;
            post.Author = string.IsNullOrWhiteSpace(user.DisplayName) ? "Intet navn endnu" : user.DisplayName;
            post.CreatedAt = DateTime.UtcNow;
            context._posts.Add(post);
            await context.SaveChangesAsync();
        }

        public async Task DeletePostAsync(Post post)
        {
            var userId = await GetCurrentUserIdAsync();
            await using var context = await _contextFactory.CreateDbContextAsync();
            var existingPost = await context._posts
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.PostID == post.PostID && p.ApplicationUserID == userId);
            if (existingPost == null)
                throw new InvalidOperationException("Opslaget findes ikke, eller du ejer det ikke.");

            context.Comment.RemoveRange(existingPost.Comments);
            context.Like.RemoveRange(existingPost.Likes);
            context._posts.Remove(existingPost);
            await context.SaveChangesAsync();
        }

        // Hent de relationer, der bruges i feedet.
        private IQueryable<Post> PostsWithRelations(ApplicationDbContext context)
        {
            return context._posts.AsNoTracking()
                .Include(p => p.ApplicationUser)
                .Include(p => p.Likes)
                .Include(p => p.Comments).ThenInclude(c => c.ApplicationUser)
                .AsSplitQuery();
        }

        public async Task<List<Post>> GetAllPostsAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await PostsWithRelations(context).ToListAsync();
        }

        public async Task<Post?> GetPostByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await PostsWithRelations(context).FirstOrDefaultAsync(p => p.PostID == id);
        }

        public async Task<List<Post>> GetPostsByUserIdAsync(string userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context._posts.Where(p => p.ApplicationUserID == userId).ToListAsync();
        }

        public async Task UpdatePostAsync(Post post)
        {
            var userId = await GetCurrentUserIdAsync();
            await using var context = await _contextFactory.CreateDbContextAsync();
            var existingPost = await context._posts.FirstOrDefaultAsync(p =>
                p.PostID == post.PostID && p.ApplicationUserID == userId);
            if (existingPost == null)
                throw new InvalidOperationException("Opslaget findes ikke, eller du ejer det ikke.");
            if (string.IsNullOrWhiteSpace(post.Title) || string.IsNullOrWhiteSpace(post.Content))
                throw new InvalidOperationException("Titel og indhold skal udfyldes.");

            existingPost.Title = post.Title.Trim();
            existingPost.Content = post.Content.Trim();
            existingPost.Image = post.Image;
            await context.SaveChangesAsync();
        }

        public async Task ToggleLikeAsync(int postId) 
        {
            var userId = await GetCurrentUserIdAsync();
            await using var context = await _contextFactory.CreateDbContextAsync();
            var like = await context.Like.FirstOrDefaultAsync(l => l.PostID == postId && l.ApplicationUserID == userId);
            if (like != null)
                context.Like.Remove(like);
            else
                context.Like.Add(new Like { PostID = postId, ApplicationUserID = userId });
            await context.SaveChangesAsync();
        }

        public async Task AddCommentAsync(int postId, string content)
        {
            var userId = await GetCurrentUserIdAsync();
            if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 1000)
                throw new InvalidOperationException("Skriv en kommentar på højst 1000 tegn.");
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.Comment.Add(new Comment
            {
                PostID = postId,
                ApplicationUserID = userId,
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }
}
