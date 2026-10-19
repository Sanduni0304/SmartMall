
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMall.API.Models
{
    [Table("ParkingRates")]
    public class ParkingRate
    {
        [Key]
        [Column("id")]
        public int id { get; set; }

        [Required]
        [Column("VehicleType")]
        public string VehicleType { get; set; } = string.Empty;

        [Column("RatePerHour", TypeName = "numeric")]
        public decimal RatePerHour { get; set; }
    }
}
