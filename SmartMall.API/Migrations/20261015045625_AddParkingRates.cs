
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddParkingRates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        INSERT INTO ""ParkingRates""
            (""VehicleType"", ""RatePerHour"")
        SELECT v.""VehicleType"", v.""RatePerHour""
        FROM (VALUES
            ('Car', 100::numeric),
            ('Bike', 50::numeric),
            ('Van', 150::numeric)
        ) AS v(""VehicleType"", ""RatePerHour"")
        WHERE NOT EXISTS (
            SELECT 1
            FROM ""ParkingRates"" p
            WHERE p.""VehicleType"" = v.""VehicleType""
        );
    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep existing parking rate records unchanged.
        }
    }
}
