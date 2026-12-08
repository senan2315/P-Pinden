using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using PaaPinden.Models;

namespace PaaPinden.Services
{
    public class YarnService : IYarnService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public YarnService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<List<RavelryYarn>> GetYarnsAsync(string? search = null)
        {
            using var client = _httpClientFactory.CreateClient("Ravelry");

            var username = _configuration["Ravelry:Username"];
            var password = _configuration["Ravelry:Password"];

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Ravelry API-oplysninger mangler.");
            }

            // Basic Authentication
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            // Endpoint
            var url = "yarns/search.json?page_size=20";

            if (!string.IsNullOrWhiteSpace(search))
            {
                url += $"&query={Uri.EscapeDataString(search)}";
            }

            // Henter og deserialiserer JSON-responsen
            var response = await client
                .GetFromJsonAsync<RavelryYarnResponse>(url);

            return response?.Yarns ?? new List<RavelryYarn>();
        }
    }
}