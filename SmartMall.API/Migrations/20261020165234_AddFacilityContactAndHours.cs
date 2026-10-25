using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFacilityContactAndHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CloseTime",
                table: "Facilities",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HotlineNumber",
                table: "Facilities",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OpenTime",
                table: "Facilities",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Facilities",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CloseTime", "HotlineNumber", "OpenTime" },
                values: new object[] { null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CloseTime",
                table: "Facilities");

            migrationBuilder.DropColumn(
                name: "HotlineNumber",
                table: "Facilities");

            migrationBuilder.DropColumn(
                name: "OpenTime",
                table: "Facilities");
        }
    }
}
