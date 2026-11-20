namespace SmartMall.API.Models
{
    public class Facility
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;

        public string? OpenTime { get; set; }
        public string? CloseTime { get; set; }
        public string? HotlineNumber { get; set; }

        // Foreign Keys
        public int? FloorId { get; set; }
        public Floor? Floor { get; set; }

        public int? MapNodeId { get; set; }
        public MapNode? MapNode { get; set; }
    }
}