using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace Testing
{
    [TestClass]
    public sealed class RecipeRepositoryTest
    {
        [TestMethod]
        //Test om der bliver gemt og tilføjet en opskrift.
        public async Task AddRecipeAsync()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            //null! fordi vi ikke har brug for UserManager og SignInManager i denne test
            var repository = new RecipeRepository(context, null!, null!);

            var recipe = new Recipe
            {
                Title = "Strikket sweater",
                Author = "Senan",
                Content = "En opskrift på en strikket sweater..",
                Difficulty = Recipe.DifficultyLevel.Begynder,
                CreatedAt = DateTime.UtcNow,
                ApplicationUserID = "test-user"
            };

            // Act
            await repository.AddRecipeAsync(recipe);

            // Assert
            var savedRecipe = await context.Recipe
                .AsNoTracking()
                .SingleAsync();

            Assert.AreEqual(recipe.Title, savedRecipe.Title);
            Assert.AreEqual(recipe.Author, savedRecipe.Author);
            Assert.AreEqual(recipe.Content, savedRecipe.Content);
        }
    }
}
