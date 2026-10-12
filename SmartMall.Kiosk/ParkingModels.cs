using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SmartMall.Kiosk
{
    [Table("ParkingFloors")]
    public class ParkingFloor : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = null!;
    }

    [Table("ParkingZones")]
    public class ParkingZone : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = null!;

        [Column("ParkingFloorId")]
        public int ParkingFloorId { get; set; }
    }

    [Table("ParkingSlots")]
    public class ParkingSlot : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("SlotNumber")]
        public string SlotNumber { get; set; } = null!;

        [Column("IsOccupied")]
        public bool IsOccupied { get; set; }

        [Column("ParkingZoneId")]
        public int ParkingZoneId { get; set; }
    }

    [Table("ParkingSessions")]
    public class ParkingSession : BaseModel
    {
        [PrimaryKey("Id", false)]
        public int Id { get; set; }

        [Column("VehicleId")]
        public int VehicleId { get; set; }

        [Column("ParkingSlotId")]
        public int ParkingSlotId { get; set; }

        [Column("EntryTime")]
        public string? EntryTime { get; set; }
    }
}