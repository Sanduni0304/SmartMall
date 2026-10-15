
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMall.API.Models
{
    [Table("parkingRates")]
    public class ParkingRate
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string VehicleType { get; set; } = string.Empty;

        [Column(TypeName = "numeric")]
        public decimal RatePerHour { get; set; }
    }
}
