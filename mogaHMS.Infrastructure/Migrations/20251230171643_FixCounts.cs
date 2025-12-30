using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemBatchId",
                table: "InventoryCountItems");

            migrationBuilder.AddColumn<int>(
                name: "DailyRestrictionId",
                table: "InventoryCounts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCounts_DailyRestrictionId",
                table: "InventoryCounts",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountItems_ItemId",
                table: "InventoryCountItems",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryCountItems_Items_ItemId",
                table: "InventoryCountItems",
                column: "ItemId",
                principalSchema: "Inventory",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryCounts_DailyRestrictions_DailyRestrictionId",
                table: "InventoryCounts",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryCountItems_Items_ItemId",
                table: "InventoryCountItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryCounts_DailyRestrictions_DailyRestrictionId",
                table: "InventoryCounts");

            migrationBuilder.DropIndex(
                name: "IX_InventoryCounts_DailyRestrictionId",
                table: "InventoryCounts");

            migrationBuilder.DropIndex(
                name: "IX_InventoryCountItems_ItemId",
                table: "InventoryCountItems");

            migrationBuilder.DropColumn(
                name: "DailyRestrictionId",
                table: "InventoryCounts");

            migrationBuilder.AddColumn<int>(
                name: "ItemBatchId",
                table: "InventoryCountItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
