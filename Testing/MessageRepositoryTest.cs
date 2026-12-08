using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace Testing
{
    [TestClass]
    public sealed class MessageRepositoryTest
    {
        [TestMethod]
        //Test om en besked bliver gemt i databasen.
        public async Task AddAsync_SavesMessage()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);
            var repository = new MessageRepository(context);

            var message = new Message
            {
                SenderID = "sender-user",
                ReceiverID = "receiver-user",
                Content = "Hej, fed opskrift!",
                SentAt = DateTime.UtcNow
            };

            // Act
            await repository.AddAsync(message);

            // Assert
            var savedMessage = await context.Message
                .AsNoTracking()
                .SingleAsync();

            Assert.AreEqual(message.SenderID, savedMessage.SenderID);
            Assert.AreEqual(message.ReceiverID, savedMessage.ReceiverID);
            Assert.AreEqual(message.Content, savedMessage.Content);
        }

        [TestMethod]
        //Test om GetConversationAsync kun returnerer beskeder mellem to brugere, sorteret efter tid.
        public async Task GetConversationAsync_ReturnsOnlyMessagesBetweenTwoUsers_InOrder()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var repository = new MessageRepository(context);
            var now = DateTime.UtcNow;

            // Sendes sidst, men tilføjes først (for at tjekke at sorteringen virker)
            await repository.AddAsync(new Message
            {
                SenderID = "user-a",
                ReceiverID = "user-b",
                Content = "Anden besked",
                SentAt = now.AddMinutes(1)
            });

            await repository.AddAsync(new Message
            {
                SenderID = "user-b",
                ReceiverID = "user-a",
                Content = "Første besked",
                SentAt = now
            });

            // Besked til en helt anden bruger, som ikke skal med
            await repository.AddAsync(new Message
            {
                SenderID = "user-a",
                ReceiverID = "user-c",
                Content = "Besked til en anden",
                SentAt = now
            });

            // Act
            var conversation = await repository.GetConversationAsync("user-a", "user-b");

            // Assert
            Assert.AreEqual(2, conversation.Count);
            Assert.AreEqual("Første besked", conversation[0].Content);
            Assert.AreEqual("Anden besked", conversation[1].Content);
        }
    }
}
