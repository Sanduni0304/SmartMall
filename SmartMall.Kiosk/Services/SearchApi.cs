
using System.Net.Http;
using System.Net.Http.Json;
using SmartMall.Kiosk.Models;

namespace SmartMall.Kiosk.Services
{
    public class SearchApi
    {
        private const string BaseUrl = "https://localhost:7006/";

        private static readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        };

        // 1. MAIN SEARCH
        public async Task<List<SearchResultDto>> SearchAsync(
            string query,
            string? category = null)
        {
            var url = $"api/search?q={Uri.EscapeDataString(query)}";

            if (!string.IsNullOrWhiteSpace(category))
                url += $"&category={Uri.EscapeDataString(category)}";

            return await _http.GetFromJsonAsync<List<SearchResultDto>>(url)
                   ?? new List<SearchResultDto>();
        }

        // 2. AUTOCOMPLETE SUGGESTIONS
        public async Task<List<SearchSuggestionDto>> GetSuggestionsAsync(
            string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
                return new List<SearchSuggestionDto>();

            var url = $"api/search/suggestions?q={Uri.EscapeDataString(query.Trim())}";

            return await _http.GetFromJsonAsync<List<SearchSuggestionDto>>(url)
                   ?? new List<SearchSuggestionDto>();
        }
    }
}
