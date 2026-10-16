using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMapNodesToOtherModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MapNodeId",
                table: "FoodDining",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MapNodeId",
                table: "Entertainment",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FoodDining_MapNodeId",
                table: "FoodDining",
                column: "MapNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Entertainment_MapNodeId",
                table: "Entertainment",
                column: "MapNodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Entertainment_MapNodes_MapNodeId",
                table: "Entertainment",
                column: "MapNodeId",
                principalTable: "MapNodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodDining_MapNodes_MapNodeId",
                table: "FoodDining",
                column: "MapNodeId",
                principalTable: "MapNodes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entertainment_MapNodes_MapNodeId",
                table: "Entertainment");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodDining_MapNodes_MapNodeId",
                table: "FoodDining");

            migrationBuilder.DropIndex(
                name: "IX_FoodDining_MapNodeId",
                table: "FoodDining");

            migrationBuilder.DropIndex(
                name: "IX_Entertainment_MapNodeId",
                table: "Entertainment");

            migrationBuilder.DropColumn(
                name: "MapNodeId",
                table: "FoodDining");

            migrationBuilder.DropColumn(
                name: "MapNodeId",
                table: "Entertainment");
        }
    }
}
