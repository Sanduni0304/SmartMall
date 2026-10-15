
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SmartMall.Kiosk.SupabaseModels
{
    [Table("ParkingZones")]
    public class ParkingZoneRow : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = string.Empty;

        [Column("ParkingFloorId")]
        public int ParkingFloorId { get; set; }
    }

    [Table("ParkingSlots")]
    public class ParkingSlotRow : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("SlotNumber")]
        public string SlotNumber { get; set; } = string.Empty;

        [Column("IsOccupied")]
        public bool IsOccupied { get; set; }

        [Column("ParkingZoneId")]
        public int ParkingZoneId { get; set; }
    }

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

    [Table("ParkingSessions")]
    public class ParkingSessionRow : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("VehicleId")]
        public int VehicleId { get; set; }

        [Column("ParkingSlotId")]
        public int ParkingSlotId { get; set; }

        [Column("EntryTime")]
        public DateTime EntryTime { get; set; }
    }


    [Table("Vehicles")]
    public class VehicleRow : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("LicensePlate")]
        public string LicensePlate { get; set; } = string.Empty;
    }

}

