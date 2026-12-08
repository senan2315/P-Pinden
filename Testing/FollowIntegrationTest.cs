using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace Testing
{
    // Hjælper: repository'et bruger en IDbContextFactory, så vi laver en til testen
    public class TestDbContextFactory : IDbContextFactory<ApplicationDbContext>
    {
        private readonly DbContextOptions<ApplicationDbContext> _options;

        public TestDbContextFactory(DbContextOptions<ApplicationDbContext> options)
        {
            _options = options;
        }

        public ApplicationDbContext CreateDbContext() => new ApplicationDbContext(_options);
    }

    [TestClass]
    public sealed class FollowIntegrationTest
    {
        private SqliteConnection _connection = null!;
        private DbContextOptions<ApplicationDbContext> _options = null!;
        private FollowRepository _repository = null!;

        [TestInitialize]
        public void Setup()
        {
            // In-memory SQLite lever, så længe forbindelsen er åben
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            _options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            using (var context = new ApplicationDbContext(_options))
            {
                context.Database.EnsureCreated(); // bygger tabeller ud fra jeres model
                context.Users.Add(new ApplicationUser { Id = "user-a", UserName = "a", NormalizedUserName = "A" });
                context.Users.Add(new ApplicationUser { Id = "user-b", UserName = "b", NormalizedUserName = "B" });
                context.SaveChanges();
            }

            _repository = new FollowRepository(new TestDbContextFactory(_options));
        }

        [TestCleanup]
        public void Cleanup()
        {
            _connection.Dispose();
        }

        [TestMethod]
        public async Task FollowAsync_SavesFollow_AndCanBeReadBack()
        {
            // Act
            await _repository.FollowAsync("user-a", "user-b");

            // Assert: læs tilbage gennem repository (ny context hver gang)
            Assert.IsTrue(await _repository.IsFollowingAsync("user-a", "user-b"));
            Assert.AreEqual(1, await _repository.CountFollowersAsync("user-b"));
            Assert.AreEqual(1, await _repository.CountFollowingAsync("user-a"));

            var followers = await _repository.GetFollowersAsync("user-b");
            Assert.AreEqual(1, followers.Count);
            Assert.AreEqual("user-a", followers[0].Id);
        }

        [TestMethod]
        public async Task UnfollowAsync_RemovesFollow()
        {
            await _repository.FollowAsync("user-a", "user-b");

            await _repository.UnfollowAsync("user-a", "user-b");

            Assert.IsFalse(await _repository.IsFollowingAsync("user-a", "user-b"));
            Assert.AreEqual(0, await _repository.CountFollowersAsync("user-b"));
        }

        [TestMethod]
        public async Task Database_RejectsDuplicateFollow()
        {
            // Vi går uden om repository'et (som selv tjekker) og rammer databasen direkte
            using var context = new ApplicationDbContext(_options);
            context.Follow.Add(new Follow { FollowerID = "user-a", FollowingID = "user-b" });
            context.Follow.Add(new Follow { FollowerID = "user-a", FollowingID = "user-b" });

            await Assert.ThrowsExactlyAsync<DbUpdateException>(async () => await context.SaveChangesAsync());
        }

        [TestMethod]
        public async Task Database_RejectsFollowingYourself()
        {
            using var context = new ApplicationDbContext(_options);
            context.Follow.Add(new Follow { FollowerID = "user-a", FollowingID = "user-a" });

            await Assert.ThrowsExactlyAsync<DbUpdateException>(async () => await context.SaveChangesAsync());
        }
    }
}
