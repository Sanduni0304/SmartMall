using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMall.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPromotionDetailsAndBusinessRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions");

            migrationBuilder.AlterColumn<int>(
                name: "ShopId",
                table: "Promotions",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
            /*
                        migrationBuilder.AddColumn<int>(
                            name: "CategoryId",
                            table: "Promotions",
                            type: "integer",
                            nullable: false,
                            defaultValue: 0);
            */

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Promotions",
                type: "integer",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "EntertainmentId",
                table: "Promotions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FoodDiningId",
                table: "Promotions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Promotions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Promotions",
                type: "boolean",
                nullable: false,
               // defaultValue: false
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                table: "Promotions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidUntil",
                table: "Promotions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_CategoryId",
                table: "Promotions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EntertainmentId",
                table: "Promotions",
                column: "EntertainmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_FoodDiningId",
                table: "Promotions",
                column: "FoodDiningId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Categories_CategoryId",
                table: "Promotions",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Entertainment_EntertainmentId",
                table: "Promotions",
                column: "EntertainmentId",
                principalTable: "Entertainment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_FoodDining_FoodDiningId",
                table: "Promotions",
                column: "FoodDiningId",
                principalTable: "FoodDining",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Categories_CategoryId",
                table: "Promotions");

            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Entertainment_EntertainmentId",
                table: "Promotions");

            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_FoodDining_FoodDiningId",
                table: "Promotions");

            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_CategoryId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_EntertainmentId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_FoodDiningId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "EntertainmentId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "FoodDiningId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "ValidUntil",
                table: "Promotions");

            migrationBuilder.AlterColumn<int>(
                name: "ShopId",
                table: "Promotions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Shops_ShopId",
                table: "Promotions",
                column: "ShopId",
                principalTable: "Shops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
