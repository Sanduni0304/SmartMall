using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFacilitySeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Facilities_Floors_FloorId",
                table: "Facilities");

            migrationBuilder.AlterColumn<int>(
                name: "FloorId",
                table: "Facilities",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "LocationText",
                table: "Facilities",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Facilities",
                columns: new[] { "Id", "Description", "FloorId", "IconUrl", "LocationText", "Name" },
                values: new object[,]
                {
                    { 1, "", null, "restrooms_icon.png", "Level 1, 2, 3", "Restrooms" },
                    { 2, "", null, "prayer_room_icon.png", "Level 2", "Prayer Room" },
                    { 3, "", null, "baby_care_icon.png", "Level 1", "Baby Care Room" },
                    { 4, "", null, "atm_icon.png", "Level 1, 2", "ATM Machines" },
                    { 5, "", null, "info_desk_icon.png", "Ground Floor", "Information Desk" },
                    { 6, "", null, "first_aid_icon.png", "Level 1", "First Aid" },
                    { 7, "", null, "wheelchair_icon.png", "All Levels", "Wheelchair Access" },
                    { 8, "", null, "elevators_icon.png", "All Levels", "Elevators & Escalators" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Facilities_Floors_FloorId",
                table: "Facilities",
                column: "FloorId",
                principalTable: "Floors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Facilities_Floors_FloorId",
                table: "Facilities");

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "LocationText",
                table: "Facilities");

            migrationBuilder.AlterColumn<int>(
                name: "FloorId",
                table: "Facilities",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Facilities_Floors_FloorId",
                table: "Facilities",
                column: "FloorId",
                principalTable: "Floors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
