using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addFinanceToDoctors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings",
                column: "DoctorId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings",
                column: "DoctorId");
        }
    }
}
