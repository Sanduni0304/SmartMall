namespace SmartMall.API.Models
{
    public class DiningStore
    {
        public int Id { get; set; }

        // Foreign Key: connects this dining store to an existing Shop
        public int ShopId { get; set; }

        // Navigation property to the general Shop information
        public Shop? Shop { get; set; }

        // Food & Dining specific information
        public string Cuisine { get; set; } = string.Empty;

        public string OpeningTime { get; set; } = string.Empty;

        public string ClosingTime { get; set; } = string.Empty;

        public string Hotline { get; set; } = string.Empty;

        public string UnitNumber { get; set; } = string.Empty;

        public string LogoPath { get; set; } = string.Empty;

        // Optional connection to the existing indoor navigation system
        public int? MapNodeId { get; set; }
    }
}
