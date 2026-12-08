
namespace SmartMall.API.DTOs
{
    public class SearchSuggestionDto
    {
        // Text displayed in the autocomplete suggestion
        public string Text { get; set; } = string.Empty;

        // Shop | Food | Entertainment | Facility | Parking
        public string Category { get; set; } = string.Empty;

        // Sub-category or additional information
        public string? Detail { get; set; }
    }
}
