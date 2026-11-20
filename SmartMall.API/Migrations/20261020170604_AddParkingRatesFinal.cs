using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddParkingRatesFinal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Entertainment"" ALTER COLUMN ""OpenTime""  DROP NOT NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Entertainment"" ALTER COLUMN ""ImageUrl""  DROP NOT NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Entertainment"" ALTER COLUMN ""CloseTime"" DROP NOT NULL;");

            migrationBuilder.Sql(@"ALTER TABLE ""Entertainment"" ADD COLUMN IF NOT EXISTS ""MapNodeId"" integer NULL;");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Entertainment_MapNodeId"" ON ""Entertainment"" (""MapNodeId"");");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op — data is intentionally preserved
        }
    }
}