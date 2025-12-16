using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCharge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "AdmissionCharges",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionCharges_DoctorId",
                table: "AdmissionCharges",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionCharges_Doctors_DoctorId",
                table: "AdmissionCharges",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionCharges_Doctors_DoctorId",
                table: "AdmissionCharges");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionCharges_DoctorId",
                table: "AdmissionCharges");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "AdmissionCharges");
        }
    }
}
