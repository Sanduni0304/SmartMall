
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SmartMall.Kiosk.Services
{
    public class HelpApi
    {
        private readonly HttpClient _httpClient = new HttpClient();

        private const string ApiUrl =
            "http://localhost:5120/api/Help/ask";

        public async Task<string> AskQuestionAsync(string question)
        {
            var request = new
            {
                question = question
            };

            var response = await _httpClient.PostAsJsonAsync(
                ApiUrl,
                request
            );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<HelpResponse>();

            return result?.Answer ?? "Sorry, no answer received.";
        }
    }

    public class HelpResponse
    {
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }
}
