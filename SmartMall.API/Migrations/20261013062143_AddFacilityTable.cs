
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    public partial class AddFacilityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Hours",
                table: "Entertainment",
                newName: "OpenTime");

            migrationBuilder.AddColumn<string>(
                name: "IconUrl",
                table: "Facilities",
                type: "text",
                nullable: false,
                defaultValue: "");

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IconUrl",
                table: "Facilities");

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
                name: "OpenTime",
                table: "Entertainment",
                newName: "Hours");
        }
    }
}
