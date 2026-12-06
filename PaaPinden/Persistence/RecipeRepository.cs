using PaaPinden.Models;
using PaaPinden.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;


namespace PaaPinden.Persistence
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly UserManager<ApplicationUser> _userManager;

        public RecipeRepository(ApplicationDbContext context, 
            AuthenticationStateProvider authenticationStateProvider,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _authenticationStateProvider = authenticationStateProvider;
            _userManager = userManager;
        }

        private async Task<string> GetCurrentUserIdAsync()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var userId = _userManager.GetUserId(authState.User);
            if (authState.User.Identity?.IsAuthenticated != true || userId == null)
                throw new UnauthorizedAccessException("Du skal være logget ind.");
            return userId;
        }

        public async Task AddRecipeAsync(Recipe recipe)
        {
            _context.Recipe.Add(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRecipeAsync(int id)
        {
            var userId = await GetCurrentUserIdAsync();
            var recipe = await _context.Recipe
                .Include(r => r.Likes)
                .Include(r => r.Comments)
                .Include(r => r.Yarns)
                .FirstOrDefaultAsync(r => r.RecipeID == id && r.ApplicationUserID == userId);

            if (recipe == null)
                throw new InvalidOperationException("Opskriften findes ikke, eller du ejer den ikke.");

            _context.Like.RemoveRange(recipe.Likes);
            _context.Comment.RemoveRange(recipe.Comments);
            _context.Yarn.RemoveRange(recipe.Yarns);
            _context.Recipe.Remove(recipe);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            return await _context.Recipe
                .Include(r => r.Likes)
                .Include(r => r.Comments).ThenInclude(c => c.ApplicationUser)
                .ToListAsync();
        }

        public async Task<Recipe?> GetRecipeByIdAsync(int id)
        {
            return await _context.Recipe
                .Include(r => r.ApplicationUser)
                .Include(r => r.Likes)
                .Include(r => r.Comments).ThenInclude(c => c.ApplicationUser)
                .FirstOrDefaultAsync(r => r.RecipeID == id);
        }

        //bruges i profilsiden
        public async Task<List<Recipe>> GetRecipesByUserIdAsync(string userId)
        {
            return await _context.Recipe
                .Where(r => r.ApplicationUserID == userId)
                .ToListAsync();
        }

        public async Task<List<Recipe>> SearchRecipesAsync(string searchTerm)
        {
            return await _context.Recipe
                .Where(r => r.Title.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task UpdateRecipeAsync(Recipe recipe)
        {
            var userId = await GetCurrentUserIdAsync();
            var existing = await _context.Recipe
                .FirstOrDefaultAsync(r => r.RecipeID == recipe.RecipeID && r.ApplicationUserID == userId);

            if (existing == null)
                throw new InvalidOperationException("Opskriften findes ikke, eller du ejer den ikke.");
            if (string.IsNullOrWhiteSpace(recipe.Title) || string.IsNullOrWhiteSpace(recipe.Content))
                throw new InvalidOperationException("Titel og indhold skal udfyldes.");

            existing.Title = recipe.Title.Trim();
            existing.Content = recipe.Content.Trim();
            existing.Difficulty = recipe.Difficulty;
            existing.Image = recipe.Image;
            await _context.SaveChangesAsync();
        }

        public async Task ToggleLikeAsync(int recipeId)
        {
            var userId = await GetCurrentUserIdAsync();
            var like = await _context.Like
                .FirstOrDefaultAsync(l => l.RecipeID == recipeId && l.ApplicationUserID == userId);

            if (like != null)
                _context.Like.Remove(like);
            else
                _context.Like.Add(new Like { RecipeID = recipeId, ApplicationUserID = userId });

            await _context.SaveChangesAsync();
        }

        public async Task AddCommentAsync(int recipeId, string content)
        {
            var userId = await GetCurrentUserIdAsync();
            if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 1000)
                throw new InvalidOperationException("Skriv en kommentar på højst 1000 tegn.");

            _context.Comment.Add(new Comment
            {
                RecipeID = recipeId,
                ApplicationUserID = userId,
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

    }
}
