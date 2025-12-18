using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProcurementModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId1",
                table: "PurchaseRequests");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseRequests_AwardedQuotationId1",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "AwardedQuotationId1",
                table: "PurchaseRequests");

            migrationBuilder.RenameTable(
                name: "PurchaseRequests",
                newName: "PurchaseRequests",
                newSchema: "Procurement");

            migrationBuilder.RenameTable(
                name: "PurchaseOrders",
                newName: "PurchaseOrders",
                newSchema: "Procurement");

            migrationBuilder.AlterColumn<string>(
                name: "RequestNumber",
                schema: "Procurement",
                table: "PurchaseRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Purpose",
                schema: "Procurement",
                table: "PurchaseRequests",
                type: "nvarchar(350)",
                maxLength: 350,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                schema: "Procurement",
                table: "PurchaseRequests",
                type: "nvarchar(750)",
                maxLength: 750,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNumber",
                schema: "Procurement",
                table: "PurchaseOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OrderNumber",
                schema: "Procurement",
                table: "PurchaseOrders",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Procurement",
                table: "PurchaseOrders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "AwardedQuotationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "AwardedQuotationId",
                principalSchema: "Procurement",
                principalTable: "PriceQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseRequests_AwardedQuotationId",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.RenameTable(
                name: "PurchaseRequests",
                schema: "Procurement",
                newName: "PurchaseRequests");

            migrationBuilder.RenameTable(
                name: "PurchaseOrders",
                schema: "Procurement",
                newName: "PurchaseOrders");

            migrationBuilder.AlterColumn<string>(
                name: "RequestNumber",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Purpose",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(350)",
                oldMaxLength: 350);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "PurchaseRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(750)",
                oldMaxLength: 750);

            migrationBuilder.AddColumn<int>(
                name: "AwardedQuotationId1",
                table: "PurchaseRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNumber",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OrderNumber",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_AwardedQuotationId1",
                table: "PurchaseRequests",
                column: "AwardedQuotationId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRequests_PriceQuotations_AwardedQuotationId1",
                table: "PurchaseRequests",
                column: "AwardedQuotationId1",
                principalSchema: "Procurement",
                principalTable: "PriceQuotations",
                principalColumn: "Id");
        }
    }
}
