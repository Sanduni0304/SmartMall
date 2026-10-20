using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddParkingRatesFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParkingSlots_ParkingZones_ParkingZoneId",
                table: "ParkingSlots");

            migrationBuilder.DropForeignKey(
                name: "FK_ParkingZones_ParkingFloors_ParkingFloorId",
                table: "ParkingZones");

            migrationBuilder.DropForeignKey(
                name: "FK_Shops_MapNodes_MapNodeId",
                table: "Shops");

            migrationBuilder.DropIndex(
                name: "IX_Shops_MapNodeId",
                table: "Shops");

            migrationBuilder.DropIndex(
                name: "IX_ParkingZones_ParkingFloorId",
                table: "ParkingZones");

            migrationBuilder.DropIndex(
                name: "IX_ParkingSlots_ParkingZoneId",
                table: "ParkingSlots");

            migrationBuilder.DropColumn(
                name: "MapNodeId",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "CloseTime",
                table: "Entertainment");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Entertainment");

            migrationBuilder.DropColumn(
                name: "UnitNumber",
                table: "Entertainment");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ParkingRates",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "OpenTime",
                table: "Entertainment",
                newName: "Hours");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ParkingRates",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Hours",
                table: "Entertainment",
                newName: "OpenTime");

            migrationBuilder.AddColumn<int>(
                name: "MapNodeId",
                table: "Shops",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CloseTime",
                table: "Entertainment",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Entertainment",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UnitNumber",
                table: "Entertainment",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shops_MapNodeId",
                table: "Shops",
                column: "MapNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingZones_ParkingFloorId",
                table: "ParkingZones",
                column: "ParkingFloorId");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSlots_ParkingZoneId",
                table: "ParkingSlots",
                column: "ParkingZoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_ParkingSlots_ParkingZones_ParkingZoneId",
                table: "ParkingSlots",
                column: "ParkingZoneId",
                principalTable: "ParkingZones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParkingZones_ParkingFloors_ParkingFloorId",
                table: "ParkingZones",
                column: "ParkingFloorId",
                principalTable: "ParkingFloors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_MapNodes_MapNodeId",
                table: "Shops",
                column: "MapNodeId",
                principalTable: "MapNodes",
                principalColumn: "Id");
        }
    }
}
