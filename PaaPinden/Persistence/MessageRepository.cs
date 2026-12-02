using PaaPinden.Data;
using Microsoft.EntityFrameworkCore;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class MessageRepository : IMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public MessageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Message message)
        {
            _context.Message.Add(message); 
            await _context.SaveChangesAsync(); 
        }

        public Task<List<Message>> GetConversationAsync(string userA, string userB) =>
            _context.Message
                .Where(m => (m.SenderID == userA && m.ReceiverID == userB) || (m.SenderID == userB && m.ReceiverID == userA))
                .OrderBy(m => m.SentAt) 
                .ToListAsync();

        public async Task<List<ApplicationUser>> GetPartnersAsync(string userId)
        {
            var ids = await _context.Message
                .Where(m => m.SenderID == userId || m.ReceiverID == userId)
                .Select(m => m.SenderID == userId ? m.ReceiverID : m.SenderID)
                .Distinct()
                .ToListAsync();

            return await _context.Users.Where(u => ids.Contains(u.Id)).ToListAsync();
        }
    }
}
