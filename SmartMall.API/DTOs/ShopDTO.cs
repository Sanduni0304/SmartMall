namespace SmartMall.API.DTOs
{
    public class ShopDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int FloorId { get; set; }
        public int CategoryId { get; set; }
    }
}