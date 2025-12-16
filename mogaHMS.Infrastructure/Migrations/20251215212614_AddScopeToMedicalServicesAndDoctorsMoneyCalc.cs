using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddScopeToMedicalServicesAndDoctorsMoneyCalc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "MedicalServices");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "ChargeDate",
                table: "AdmissionCharges");

            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "MedicalServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MedicalServiceId",
                table: "AdmissionCharges",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionCharges_MedicalServiceId",
                table: "AdmissionCharges",
                column: "MedicalServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionCharges_MedicalServices_MedicalServiceId",
                table: "AdmissionCharges",
                column: "MedicalServiceId",
                principalTable: "MedicalServices",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionCharges_MedicalServices_MedicalServiceId",
                table: "AdmissionCharges");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionCharges_MedicalServiceId",
                table: "AdmissionCharges");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "MedicalServices");

            migrationBuilder.DropColumn(
                name: "MedicalServiceId",
                table: "AdmissionCharges");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "MedicalServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "Price",
                table: "Doctors",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChargeDate",
                table: "AdmissionCharges",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
