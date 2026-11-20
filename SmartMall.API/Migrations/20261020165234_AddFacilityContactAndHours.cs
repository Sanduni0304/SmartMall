using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddFacilityContactAndHours : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ADD COLUMN IF NOT EXISTS ""CloseTime""     text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ADD COLUMN IF NOT EXISTS ""HotlineNumber"" text NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ADD COLUMN IF NOT EXISTS ""OpenTime""      text NULL;");

            migrationBuilder.Sql(@"
                UPDATE ""Facilities""
                SET ""CloseTime"" = NULL, ""HotlineNumber"" = NULL, ""OpenTime"" = NULL
                WHERE ""Id"" BETWEEN 1 AND 8;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op — data is intentionally preserved
        }
    }
}