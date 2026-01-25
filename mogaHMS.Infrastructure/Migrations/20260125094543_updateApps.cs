using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateApps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "PatientInsurance");

            migrationBuilder.AlterColumn<int>(
                name: "InsurancePlanId",
                table: "PatientInsurance",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "InsuranceCompanyId",
                table: "PatientInsurance",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "InsuranceAmount",
                table: "MedicalServiceDetail",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "InsuranceCategoryId",
                table: "MedicalServiceDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InsuranceCompanyId",
                table: "MedicalServiceDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InsurancePlanId",
                table: "MedicalServiceDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PatientAmount",
                table: "MedicalServiceDetail",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "MedicalServiceDetail",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsInsurance",
                table: "Appointments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PatientInsuranceId",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalServiceDetail_InsuranceCategoryId",
                table: "MedicalServiceDetail",
                column: "InsuranceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalServiceDetail_InsuranceCompanyId",
                table: "MedicalServiceDetail",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalServiceDetail_InsurancePlanId",
                table: "MedicalServiceDetail",
                column: "InsurancePlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalServiceDetail_InsuranceCategories_InsuranceCategoryId",
                table: "MedicalServiceDetail",
                column: "InsuranceCategoryId",
                principalTable: "InsuranceCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalServiceDetail_InsuranceCompanies_InsuranceCompanyId",
                table: "MedicalServiceDetail",
                column: "InsuranceCompanyId",
                principalTable: "InsuranceCompanies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalServiceDetail_InsurancePlans_InsurancePlanId",
                table: "MedicalServiceDetail",
                column: "InsurancePlanId",
                principalTable: "InsurancePlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalServiceDetail_InsuranceCategories_InsuranceCategoryId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalServiceDetail_InsuranceCompanies_InsuranceCompanyId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalServiceDetail_InsurancePlans_InsurancePlanId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropIndex(
                name: "IX_MedicalServiceDetail_InsuranceCategoryId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropIndex(
                name: "IX_MedicalServiceDetail_InsuranceCompanyId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropIndex(
                name: "IX_MedicalServiceDetail_InsurancePlanId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "InsuranceAmount",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "InsuranceCategoryId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "InsuranceCompanyId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "InsurancePlanId",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "PatientAmount",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "MedicalServiceDetail");

            migrationBuilder.DropColumn(
                name: "IsInsurance",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "PatientInsuranceId",
                table: "Appointments");

            migrationBuilder.AlterColumn<int>(
                name: "InsurancePlanId",
                table: "PatientInsurance",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "InsuranceCompanyId",
                table: "PatientInsurance",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ExpiryDate",
                table: "PatientInsurance",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }
    }
}
