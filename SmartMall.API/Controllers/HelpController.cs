
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace SmartMall.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelpController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public HelpController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient();
        _configuration = configuration;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> AskQuestion(
        [FromBody] HelpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                message = "Please enter a question."
            });
        }

        try
        {
            string baseUrl = _configuration["AIService:BaseUrl"]!;

            var response = await _httpClient.PostAsJsonAsync(
                $"{baseUrl}/api/ask",
                request
            );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<HelpResponse>();

            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "AI service is currently unavailable."
            });
        }
    }
}

public class HelpRequest
{
    public string Question { get; set; } = string.Empty;
}

public class HelpResponse
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
