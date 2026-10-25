
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddParkingZonesAndSlots : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Insert Parking Floors
            migrationBuilder.Sql(@"
                INSERT INTO ""ParkingFloors"" (""Name"")
                SELECT v.""Name""
                FROM (VALUES
                    ('Ground Floor')
                ) AS v(""Name"")
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM ""ParkingFloors"" p
                    WHERE p.""Name"" = v.""Name""
                );
            ");

            // 2. Insert Parking Zones
            migrationBuilder.Sql(@"
                INSERT INTO ""ParkingZones"" (""Name"", ""ParkingFloorId"")
                SELECT v.""Name"", f.""Id""
                FROM (VALUES
                    ('Zone A'),
                    ('Zone B'),
                    ('Zone C')
                ) AS v(""Name"")
                CROSS JOIN ""ParkingFloors"" f
                WHERE f.""Name"" = 'Ground Floor'
                  AND NOT EXISTS (
                    SELECT 1
                    FROM ""ParkingZones"" p
                    WHERE p.""Name"" = v.""Name""
                );
            ");

            // 3. Insert Parking Slots
            migrationBuilder.Sql(@"
                INSERT INTO ""ParkingSlots""
                    (""SlotNumber"", ""IsOccupied"", ""ParkingZoneId"")
                SELECT v.""SlotNumber"", v.""IsOccupied"", z.""Id""
                FROM (VALUES
                    ('A-01', FALSE, 'Zone A'),
                    ('A-02', FALSE, 'Zone A'),
                    ('B-01', FALSE, 'Zone B'),
                    ('B-02', FALSE, 'Zone B'),
                    ('C-01', FALSE, 'Zone C'),
                    ('C-02', FALSE, 'Zone C')
                ) AS v(""SlotNumber"", ""IsOccupied"", ""ZoneName"")
                JOIN ""ParkingZones"" z
                    ON z.""Name"" = v.""ZoneName""
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM ""ParkingSlots"" s
                    WHERE s.""SlotNumber"" = v.""SlotNumber""
                );
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep existing parking data unchanged.
        }
    }
}
