namespace SmartMall.API.DTOs
{
    public class FacilityDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;

        // Input fields for Create/Update via Swagger
        public string? OpenTime { get; set; }
        public string? CloseTime { get; set; }
        public string? HotlineNumber { get; set; }

        public int? FloorId { get; set; }
        public int? MapNodeId { get; set; }

        // Output fields — filled from MapNode navigation
        public double MapX { get; set; }
        public double MapY { get; set; }
    }
}