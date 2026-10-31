namespace SmartMall.API.DTOs
{
    public class PromotionDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public bool IsActive { get; set; }

        // The foreign key for the category
        public int? CategoryId { get; set; }
        public CategoryDTO? Category { get; set; }

        // The newly added Navigation fields
        public string StoreName { get; set; } = string.Empty;
        public int? MapNodeId { get; set; }
    }
}
