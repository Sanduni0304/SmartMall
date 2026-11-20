using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddFacilitySeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Facilities_Floors_FloorId') THEN
                        ALTER TABLE ""Facilities"" DROP CONSTRAINT ""FK_Facilities_Floors_FloorId"";
                    END IF;
                END $$;
            ");

            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ALTER COLUMN ""FloorId"" DROP NOT NULL;");

            migrationBuilder.Sql(@"ALTER TABLE ""Facilities"" ADD COLUMN IF NOT EXISTS ""LocationText"" text NOT NULL DEFAULT '';");

            migrationBuilder.Sql(@"
                INSERT INTO ""Facilities"" (""Id"", ""Description"", ""FloorId"", ""IconUrl"", ""LocationText"", ""Name"")
                VALUES
                    (1, '', NULL, 'restrooms_icon.png',   'Level 1, 2, 3', 'Restrooms'),
                    (2, '', NULL, 'prayer_room_icon.png', 'Level 2',       'Prayer Room'),
                    (3, '', NULL, 'baby_care_icon.png',   'Level 1',       'Baby Care Room'),
                    (4, '', NULL, 'atm_icon.png',         'Level 1, 2',    'ATM Machines'),
                    (5, '', NULL, 'info_desk_icon.png',   'Ground Floor',  'Information Desk'),
                    (6, '', NULL, 'first_aid_icon.png',   'Level 1',       'First Aid'),
                    (7, '', NULL, 'wheelchair_icon.png',  'All Levels',    'Wheelchair Access'),
                    (8, '', NULL, 'elevators_icon.png',   'All Levels',    'Elevators & Escalators')
                ON CONFLICT (""Id"") DO NOTHING;
            ");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Facilities_Floors_FloorId') THEN
                        ALTER TABLE ""Facilities""
                            ADD CONSTRAINT ""FK_Facilities_Floors_FloorId""
                            FOREIGN KEY (""FloorId"") REFERENCES ""Floors""(""Id"");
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