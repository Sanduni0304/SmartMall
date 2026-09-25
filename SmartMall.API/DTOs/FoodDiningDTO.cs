namespace SmartMall.API.DTOs
{
    // DTO used to send Food & Dining information
    // from the API to the WPF Kiosk.
    public class FoodDiningDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public int FloorId { get; set; }

        public string FloorName { get; set; } = string.Empty;

        public int FloorLevel { get; set; }

        // Food & Dining specific information
        public string Cuisine { get; set; } = string.Empty;

        public string OpeningTime { get; set; } = string.Empty;

        public string ClosingTime { get; set; } = string.Empty;

        public string Hotline { get; set; } = string.Empty;

        public string UnitNumber { get; set; } = string.Empty;

        public string LogoPath { get; set; } = string.Empty;

        // Used later when connecting the restaurant
        // to the indoor navigation system.
        public int? MapNodeId { get; set; }
    }
}
