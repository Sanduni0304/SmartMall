using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartMall.API.Migrations
{
    public partial class AddMapNodeToShop : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Add the nullable MapNodeId column to Shops
            migrationBuilder.AddColumn<int>(
                name: "MapNodeId",
                table: "Shops",
                type: "integer",
                nullable: true);

            // 2. Create the index
            migrationBuilder.CreateIndex(
                name: "IX_Shops_MapNodeId",
                table: "Shops",
                column: "MapNodeId");

            // 3. Link it to the MapNodes table
            migrationBuilder.AddForeignKey(
                name: "FK_Shops_MapNodes_MapNodeId",
                table: "Shops",
                column: "MapNodeId",
                principalTable: "MapNodes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_MapNodes_MapNodeId",
                table: "Shops");

            migrationBuilder.DropIndex(
                name: "IX_Shops_MapNodeId",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "MapNodeId",
                table: "Shops");
        }
    }
}