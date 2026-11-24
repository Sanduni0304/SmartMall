namespace SmartMall.API.DTOs
{
    public class SearchResultDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Shop | Food | Entertainment | Facility | Parking
        public string Category { get; set; } = string.Empty;

        // Sub-category name, location text, or parking info line
        public string? Detail { get; set; }

        public string? FloorName { get; set; }

        public string? UnitNumber { get; set; }

        public string? ImageUrl { get; set; }

        // Used by the kiosk to start navigation (A* destination)
        public int? MapNodeId { get; set; }

        // Parking info results have no map node, so they can't be navigated to
        public bool IsNavigable => MapNodeId.HasValue;

        public int? FloorId { get; set; }
    }
}
