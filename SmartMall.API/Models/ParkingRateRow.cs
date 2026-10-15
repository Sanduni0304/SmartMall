using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SmartMall.Kiosk.SupabaseModels
{
    [Table("ParkingRates")]
    public class ParkingRateRow : BaseModel
    {
        [PrimaryKey("id", false)]
        public int Id { get; set; }

        [Column("VehicleType")]
        public string VehicleType { get; set; } = string.Empty;

        [Column("RatePerHour")]
        public decimal RatePerHour { get; set; }
    }
}