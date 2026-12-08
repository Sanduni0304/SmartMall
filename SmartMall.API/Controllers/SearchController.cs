
using Microsoft.AspNetCore.Mvc;
using SmartMall.API.DTOs;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly SearchService _searchService;

    public SearchController(SearchService searchService)
    {
        _searchService = searchService;
    }

    // GET /api/search?q=pizza
    // GET /api/search?q=pizza&category=Food
    [HttpGet]
    public async Task<ActionResult<List<SearchResultDto>>> Get(
        [FromQuery] string? q,
        [FromQuery] string? category = null)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
            return Ok(new List<SearchResultDto>());

        var results = await _searchService.SearchAsync(q, category);

        return Ok(results);
    }

    // GET /api/search/suggestions?q=mo
    [HttpGet("suggestions")]
    public async Task<ActionResult<List<SearchSuggestionDto>>> GetSuggestions(
        [FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
            return Ok(new List<SearchSuggestionDto>());

        var suggestions = await _searchService.GetSuggestionsAsync(q);

        return Ok(suggestions);
    }
}
