
namespace SmartMall.Kiosk.Models
{
    public class SearchSuggestionDto
    {
        public string Text { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string? Detail { get; set; }
    }
}
