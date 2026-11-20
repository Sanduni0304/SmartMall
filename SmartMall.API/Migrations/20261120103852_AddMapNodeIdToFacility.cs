using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddMapNodeIdToFacility : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Promotions"" ADD COLUMN IF NOT EXISTS ""MapNodeId"" integer NULL;");
            migrationBuilder.Sql(@"ALTER TABLE ""Promotions"" ADD COLUMN IF NOT EXISTS ""StoreName"" text NULL;");

            migrationBuilder.Sql(@"ALTER TABLE ""MapEdges"" ALTER COLUMN ""Distance"" DROP NOT NULL;");

            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ADD COLUMN IF NOT EXISTS ""MapNodeId"" integer NULL;");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Facilities_MapNodeId"" ON ""Facilities"" (""MapNodeId"");");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Facilities_MapNodes_MapNodeId') THEN
                        ALTER TABLE ""Facilities""
                            ADD CONSTRAINT ""FK_Facilities_MapNodes_MapNodeId""
                            FOREIGN KEY (""MapNodeId"") REFERENCES ""MapNodes""(""Id"")
                            ON DELETE SET NULL;
                    END IF;
                END $$;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op — data is intentionally preserved
        }
    }
}