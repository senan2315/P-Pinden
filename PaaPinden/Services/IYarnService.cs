using PaaPinden.Models;

namespace PaaPinden.Services
{
    public interface IYarnService
    {
        Task<List<RavelryYarn>> GetYarnsAsync(string? search = null);
    }
}