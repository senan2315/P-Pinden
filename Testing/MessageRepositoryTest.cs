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
    }
}
