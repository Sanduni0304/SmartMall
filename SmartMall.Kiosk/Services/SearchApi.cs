using System.Net.Http;
using System.Net.Http.Json;
using SmartMall.Kiosk.Models;

namespace SmartMall.Kiosk.Services
{
    public class SearchApi
    {
        // TODO: use the same URL/port your API runs on (see launchSettings.json in SmartMall.API)
        private const string BaseUrl = "https://localhost:7006/";

        private static readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<List<SearchResultDto>> SearchAsync(string query, string? category = null)
        {
            var url = $"api/search?q={Uri.EscapeDataString(query)}";
            if (!string.IsNullOrWhiteSpace(category))
                url += $"&category={Uri.EscapeDataString(category)}";

            return await _http.GetFromJsonAsync<List<SearchResultDto>>(url)
                   ?? new List<SearchResultDto>();
        }
    }
}