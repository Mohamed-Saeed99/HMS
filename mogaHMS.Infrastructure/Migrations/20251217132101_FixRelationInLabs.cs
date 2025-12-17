using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationInLabs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabOrders_Staffs_AssignedTechnicianId",
                table: "LabOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_LabResults_Staffs_PerformedById",
                table: "LabResults");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyOrders_Staffs_AssignedTechnicianId",
                table: "RadiologyOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyResults_Staffs_PerformedById",
                table: "RadiologyResults");

            migrationBuilder.AddForeignKey(
                name: "FK_LabOrders_Doctors_AssignedTechnicianId",
                table: "LabOrders",
                column: "AssignedTechnicianId",
                principalTable: "Doctors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabResults_Doctors_PerformedById",
                table: "LabResults",
                column: "PerformedById",
                principalTable: "Doctors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyOrders_Doctors_AssignedTechnicianId",
                table: "RadiologyOrders",
                column: "AssignedTechnicianId",
                principalTable: "Doctors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyResults_Doctors_PerformedById",
                table: "RadiologyResults",
                column: "PerformedById",
                principalTable: "Doctors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabOrders_Doctors_AssignedTechnicianId",
                table: "LabOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_LabResults_Doctors_PerformedById",
                table: "LabResults");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyOrders_Doctors_AssignedTechnicianId",
                table: "RadiologyOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyResults_Doctors_PerformedById",
                table: "RadiologyResults");

            migrationBuilder.AddForeignKey(
                name: "FK_LabOrders_Staffs_AssignedTechnicianId",
                table: "LabOrders",
                column: "AssignedTechnicianId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabResults_Staffs_PerformedById",
                table: "LabResults",
                column: "PerformedById",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyOrders_Staffs_AssignedTechnicianId",
                table: "RadiologyOrders",
                column: "AssignedTechnicianId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyResults_Staffs_PerformedById",
                table: "RadiologyResults",
                column: "PerformedById",
                principalTable: "Staffs",
                principalColumn: "Id");
        }
    }
}
