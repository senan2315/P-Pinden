using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public interface IMessageRepository
    {
        Task AddAsync(Message message);
        Task<List<Message>> GetConversationAsync(string userA, string userB);
        Task<List<ApplicationUser>> GetPartnersAsync(string userId); 
    }
}
