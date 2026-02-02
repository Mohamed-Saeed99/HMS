using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addAccountToInsuranceCompanies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountTreeId",
                table: "InsuranceCompanies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCompanies_AccountTreeId",
                table: "InsuranceCompanies",
                column: "AccountTreeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceCompanies_AccountTree_AccountTreeId",
                table: "InsuranceCompanies",
                column: "AccountTreeId",
                principalSchema: "Accounting",
                principalTable: "AccountTree",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceCompanies_AccountTree_AccountTreeId",
                table: "InsuranceCompanies");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceCompanies_AccountTreeId",
                table: "InsuranceCompanies");

            migrationBuilder.DropColumn(
                name: "AccountTreeId",
                table: "InsuranceCompanies");
        }
    }
}
