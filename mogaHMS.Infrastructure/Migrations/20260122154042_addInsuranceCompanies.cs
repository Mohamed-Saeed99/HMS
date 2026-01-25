using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addInsuranceCompanies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceCategories_InsuranceCompanies_InsuranceCompanyId",
                table: "InsuranceCategories");

            migrationBuilder.DropColumn(
                name: "ContractEndDate",
                table: "InsuranceCompanies");

            migrationBuilder.DropColumn(
                name: "ContractStartDate",
                table: "InsuranceCompanies");

            migrationBuilder.RenameColumn(
                name: "Rate",
                table: "InsuranceCategories",
                newName: "PatientSharePercentage");

            migrationBuilder.RenameColumn(
                name: "InsuranceCompanyId",
                table: "InsuranceCategories",
                newName: "InsurancePlanId");

            migrationBuilder.RenameIndex(
                name: "IX_InsuranceCategories_InsuranceCompanyId",
                table: "InsuranceCategories",
                newName: "IX_InsuranceCategories_InsurancePlanId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "InsuranceCompanies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "InsuranceCompanies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "InsuranceCompanies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "CoveragePercentage",
                table: "InsuranceCategories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "InsuranceCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "InsurancePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
                    ContractName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DefaultCoveragePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DefaultPatientSharePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsurancePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsurancePlans_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InsurancePlans_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InsurancePlans_InsuranceCompanies_InsuranceCompanyId",
                        column: x => x.InsuranceCompanyId,
                        principalTable: "InsuranceCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientInsurance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
                    InsurancePlanId = table.Column<int>(type: "int", nullable: false),
                    InsuranceCategoryId = table.Column<int>(type: "int", nullable: true),
                    PolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientInsurance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientInsurance_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInsurance_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInsurance_InsuranceCategories_InsuranceCategoryId",
                        column: x => x.InsuranceCategoryId,
                        principalTable: "InsuranceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PatientInsurance_InsuranceCompanies_InsuranceCompanyId",
                        column: x => x.InsuranceCompanyId,
                        principalTable: "InsuranceCompanies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInsurance_InsurancePlans_InsurancePlanId",
                        column: x => x.InsurancePlanId,
                        principalTable: "InsurancePlans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientInsurance_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InsurancePlans_CreatedById",
                table: "InsurancePlans",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InsurancePlans_InsuranceCompanyId",
                table: "InsurancePlans",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InsurancePlans_UpdatedById",
                table: "InsurancePlans",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_CreatedById",
                table: "PatientInsurance",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_InsuranceCategoryId",
                table: "PatientInsurance",
                column: "InsuranceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_InsuranceCompanyId",
                table: "PatientInsurance",
                column: "InsuranceCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_InsurancePlanId",
                table: "PatientInsurance",
                column: "InsurancePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_PatientId",
                table: "PatientInsurance",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInsurance_UpdatedById",
                table: "PatientInsurance",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceCategories_InsurancePlans_InsurancePlanId",
                table: "InsuranceCategories",
                column: "InsurancePlanId",
                principalTable: "InsurancePlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceCategories_InsurancePlans_InsurancePlanId",
                table: "InsuranceCategories");

            migrationBuilder.DropTable(
                name: "PatientInsurance");

            migrationBuilder.DropTable(
                name: "InsurancePlans");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "InsuranceCompanies");

            migrationBuilder.DropColumn(
                name: "CoveragePercentage",
                table: "InsuranceCategories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "InsuranceCategories");

            migrationBuilder.RenameColumn(
                name: "PatientSharePercentage",
                table: "InsuranceCategories",
                newName: "Rate");

            migrationBuilder.RenameColumn(
                name: "InsurancePlanId",
                table: "InsuranceCategories",
                newName: "InsuranceCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_InsuranceCategories_InsurancePlanId",
                table: "InsuranceCategories",
                newName: "IX_InsuranceCategories_InsuranceCompanyId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "InsuranceCompanies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "InsuranceCompanies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ContractEndDate",
                table: "InsuranceCompanies",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "ContractStartDate",
                table: "InsuranceCompanies",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceCategories_InsuranceCompanies_InsuranceCompanyId",
                table: "InsuranceCategories",
                column: "InsuranceCompanyId",
                principalTable: "InsuranceCompanies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
