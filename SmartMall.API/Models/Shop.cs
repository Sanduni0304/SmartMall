namespace SmartMall.API.Models
{
    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Foreign Key
        public int FloorId { get; set; }
        public Floor? Floor { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}