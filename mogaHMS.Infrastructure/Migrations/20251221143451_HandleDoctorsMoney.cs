using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class HandleDoctorsMoney : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MedicalServiceName",
                table: "ShiftMedicalServices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(350)",
                oldMaxLength: 350,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "ShiftMedicalServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinancialClosed",
                table: "RadiologyOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMedicalClosed",
                table: "RadiologyOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ShiftId",
                table: "RadiologyOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinancialClosed",
                table: "LabOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMedicalClosed",
                table: "LabOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ShiftId",
                table: "LabOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinancialClosed",
                table: "EmergencyVisits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMedicalClosed",
                table: "EmergencyVisits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MedicalServiceId",
                table: "EmergencyVisits",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShiftId",
                table: "EmergencyVisits",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "Doctors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AccountTreeId",
                table: "Doctors",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftMedicalServices_DoctorId",
                table: "ShiftMedicalServices",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyOrders_ShiftId",
                table: "RadiologyOrders",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_LabOrders_ShiftId",
                table: "LabOrders",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_MedicalServiceId",
                table: "EmergencyVisits",
                column: "MedicalServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyVisits_ShiftId",
                table: "EmergencyVisits",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_AccountTreeId",
                table: "Doctors",
                column: "AccountTreeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_AccountTree_AccountTreeId",
                table: "Doctors",
                column: "AccountTreeId",
                principalSchema: "Accounting",
                principalTable: "AccountTree",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmergencyVisits_MedicalServices_MedicalServiceId",
                table: "EmergencyVisits",
                column: "MedicalServiceId",
                principalTable: "MedicalServices",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmergencyVisits_Shifts_ShiftId",
                table: "EmergencyVisits",
                column: "ShiftId",
                principalTable: "Shifts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabOrders_Shifts_ShiftId",
                table: "LabOrders",
                column: "ShiftId",
                principalTable: "Shifts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RadiologyOrders_Shifts_ShiftId",
                table: "RadiologyOrders",
                column: "ShiftId",
                principalTable: "Shifts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftMedicalServices_Doctors_DoctorId",
                table: "ShiftMedicalServices",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_AccountTree_AccountTreeId",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_EmergencyVisits_MedicalServices_MedicalServiceId",
                table: "EmergencyVisits");

            migrationBuilder.DropForeignKey(
                name: "FK_EmergencyVisits_Shifts_ShiftId",
                table: "EmergencyVisits");

            migrationBuilder.DropForeignKey(
                name: "FK_LabOrders_Shifts_ShiftId",
                table: "LabOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_RadiologyOrders_Shifts_ShiftId",
                table: "RadiologyOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ShiftMedicalServices_Doctors_DoctorId",
                table: "ShiftMedicalServices");

            migrationBuilder.DropIndex(
                name: "IX_ShiftMedicalServices_DoctorId",
                table: "ShiftMedicalServices");

            migrationBuilder.DropIndex(
                name: "IX_RadiologyOrders_ShiftId",
                table: "RadiologyOrders");

            migrationBuilder.DropIndex(
                name: "IX_LabOrders_ShiftId",
                table: "LabOrders");

            migrationBuilder.DropIndex(
                name: "IX_EmergencyVisits_MedicalServiceId",
                table: "EmergencyVisits");

            migrationBuilder.DropIndex(
                name: "IX_EmergencyVisits_ShiftId",
                table: "EmergencyVisits");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_AccountTreeId",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "ShiftMedicalServices");

            migrationBuilder.DropColumn(
                name: "IsFinancialClosed",
                table: "RadiologyOrders");

            migrationBuilder.DropColumn(
                name: "IsMedicalClosed",
                table: "RadiologyOrders");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "RadiologyOrders");

            migrationBuilder.DropColumn(
                name: "IsFinancialClosed",
                table: "LabOrders");

            migrationBuilder.DropColumn(
                name: "IsMedicalClosed",
                table: "LabOrders");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "LabOrders");

            migrationBuilder.DropColumn(
                name: "IsFinancialClosed",
                table: "EmergencyVisits");

            migrationBuilder.DropColumn(
                name: "IsMedicalClosed",
                table: "EmergencyVisits");

            migrationBuilder.DropColumn(
                name: "MedicalServiceId",
                table: "EmergencyVisits");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "EmergencyVisits");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "AccountTreeId",
                table: "Doctors");

            migrationBuilder.AlterColumn<string>(
                name: "MedicalServiceName",
                table: "ShiftMedicalServices",
                type: "nvarchar(350)",
                maxLength: 350,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
