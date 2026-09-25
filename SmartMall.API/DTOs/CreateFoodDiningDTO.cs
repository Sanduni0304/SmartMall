namespace SmartMall.API.DTOs
{
    // DTO used when creating a new Food & Dining store.
    // It contains the information required to create
    // both the Shop and its DiningStore details.
    public class CreateFoodDiningDTO
    {
        // General Shop information
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Existing Category and Floor IDs
        public int FloorId { get; set; }

        public int CategoryId { get; set; }

        // Food & Dining specific information
        public string Cuisine { get; set; } = string.Empty;

        public string OpeningTime { get; set; } = string.Empty;

        public string ClosingTime { get; set; } = string.Empty;

        public string Hotline { get; set; } = string.Empty;

        public string UnitNumber { get; set; } = string.Empty;

        public string LogoPath { get; set; } = string.Empty;

        // Optional connection to the existing navigation system
        public int? MapNodeId { get; set; }
    }
}
