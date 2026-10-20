namespace SmartMall.API.Models
{
    public class ParkingRate
    {
        public int Id { get; set; }

        public string VehicleType { get; set; } = string.Empty;

        public decimal RatePerHour { get; set; }
    }
}
