using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddParkingRatesFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Entertainment",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Entertainment",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Entertainment",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<string>(
                name: "OpenTime",
                table: "Entertainment",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "Entertainment",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "CloseTime",
                table: "Entertainment",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_Entertainment_MapNodeId",
                table: "Entertainment",
                column: "MapNodeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Entertainment_MapNodeId",
                table: "Entertainment");

            migrationBuilder.AlterColumn<string>(
                name: "OpenTime",
                table: "Entertainment",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "Entertainment",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CloseTime",
                table: "Entertainment",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "Entertainment",
                columns: new[] { "Id", "CategoryId", "CloseTime", "Description", "FloorId", "Hotline", "ImageUrl", "MapNodeId", "Name", "OpenTime", "UnitNumber" },
                values: new object[,]
                {
                    { 1, 1, null, "3D & IMAX Cinema", 3, "0112345678", null, null, "Movie Theaters", null, null },
                    { 2, 2, null, "Arcade & VR Games", 3, "0112345679", null, null, "Gaming Zone", null, null },
                    { 3, 3, null, "Fun zone for toddlers", 2, "0112345680", null, null, "Kids Play Area", null, null }
                });
        }
    }
}
