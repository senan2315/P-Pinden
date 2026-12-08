using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace Testing
{
    [TestClass]
    public sealed class RecipeRepositoryTest
    {
        // Test af, om en opskrift bliver tilføjet og gemt korrekt.
        [TestMethod]
        public async Task AddRecipeAsync()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            // null! fordi AuthenticationStateProvider og UserManager
            // ikke anvendes i denne test.
            var repository = new RecipeRepository(context, null!, null!);

            var recipe = new Recipe
            {
                Title = "Strikket sweater",
                Author = "Senan",
                Content = "En opskrift på en strikket sweater.",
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
            Assert.AreEqual(recipe.Difficulty, savedRecipe.Difficulty);
        }

        // Test af, om søgningen returnerer den korrekte opskrift.
        [TestMethod]
        public async Task SearchRecipesAsync()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var repository = new RecipeRepository(context, null!, null!);

            var recipe1 = new Recipe
            {
                Title = "Strikket sweater",
                Author = "Senan",
                Content = "Opskrift på en sweater",
                ApplicationUserID = "test-user"
            };

            var recipe2 = new Recipe
            {
                Title = "Strikkede sokker",
                Author = "Senan",
                Content = "Opskrift på sokker",
                ApplicationUserID = "test-user"
            };

            context.Recipe.Add(recipe1);
            context.Recipe.Add(recipe2);

            await context.SaveChangesAsync();

            // Act
            var result = await repository.SearchRecipesAsync("sweater");

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(recipe1.Title, result[0].Title);
        }
    }
}