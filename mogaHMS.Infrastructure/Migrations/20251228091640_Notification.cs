using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Notification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRating_AspNetUsers_CreatedById",
                table: "DoctorRating");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRating_AspNetUsers_UpdatedById",
                table: "DoctorRating");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRating_Doctors_DoctorId",
                table: "DoctorRating");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedule_AspNetUsers_CreatedById",
                table: "DoctorSchedule");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedule_AspNetUsers_UpdatedById",
                table: "DoctorSchedule");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedule_Doctors_DoctorId",
                table: "DoctorSchedule");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_JobTypes_JobTypeId",
                table: "Staffs");

            migrationBuilder.DropTable(
                name: "JobTypes");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_JobTypeId",
                table: "Staffs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorSchedule",
                table: "DoctorSchedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorRating",
                table: "DoctorRating");

            migrationBuilder.EnsureSchema(
                name: "MasterData");

            migrationBuilder.RenameTable(
                name: "DoctorSchedule",
                newName: "DoctorSchedules");

            migrationBuilder.RenameTable(
                name: "DoctorRating",
                newName: "DoctorRatings");

            migrationBuilder.RenameColumn(
                name: "JobTypeId",
                table: "Staffs",
                newName: "JobType");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedule_UpdatedById",
                table: "DoctorSchedules",
                newName: "IX_DoctorSchedules_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedule_DoctorId",
                table: "DoctorSchedules",
                newName: "IX_DoctorSchedules_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedule_CreatedById",
                table: "DoctorSchedules",
                newName: "IX_DoctorSchedules_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRating_UpdatedById",
                table: "DoctorRatings",
                newName: "IX_DoctorRatings_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRating_DoctorId",
                table: "DoctorRatings",
                newName: "IX_DoctorRatings_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRating_CreatedById",
                table: "DoctorRatings",
                newName: "IX_DoctorRatings_CreatedById");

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorSchedules",
                table: "DoctorSchedules",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorRatings",
                table: "DoctorRatings",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DoctorFinancialSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorFinancialSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorFinancialSettings_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorFinancialSettings_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorFinancialSettings_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoctorFinancialTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorFinancialTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorFinancialTransactions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorFinancialTransactions_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorFinancialTransactions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoctorMonthlyStatements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    GrossAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Expenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DoctorShare = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HospitalShare = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorMonthlyStatements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorMonthlyStatements_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorMonthlyStatements_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoctorMonthlyStatements_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                schema: "MasterData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_CreatedById",
                table: "DoctorFinancialSettings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings",
                column: "DoctorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_UpdatedById",
                table: "DoctorFinancialSettings",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialTransactions_CreatedById",
                table: "DoctorFinancialTransactions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialTransactions_DoctorId",
                table: "DoctorFinancialTransactions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialTransactions_UpdatedById",
                table: "DoctorFinancialTransactions",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorMonthlyStatements_CreatedById",
                table: "DoctorMonthlyStatements",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorMonthlyStatements_DoctorId",
                table: "DoctorMonthlyStatements",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorMonthlyStatements_UpdatedById",
                table: "DoctorMonthlyStatements",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRatings_AspNetUsers_CreatedById",
                table: "DoctorRatings",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRatings_AspNetUsers_UpdatedById",
                table: "DoctorRatings",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRatings_Doctors_DoctorId",
                table: "DoctorRatings",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_AccountTree_AccountTreeId",
                table: "Doctors",
                column: "AccountTreeId",
                principalSchema: "Accounting",
                principalTable: "AccountTree",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedules_AspNetUsers_CreatedById",
                table: "DoctorSchedules",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedules_AspNetUsers_UpdatedById",
                table: "DoctorSchedules",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedules_Doctors_DoctorId",
                table: "DoctorSchedules",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_DoctorRatings_AspNetUsers_CreatedById",
                table: "DoctorRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRatings_AspNetUsers_UpdatedById",
                table: "DoctorRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorRatings_Doctors_DoctorId",
                table: "DoctorRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_AccountTree_AccountTreeId",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_AspNetUsers_CreatedById",
                table: "DoctorSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_AspNetUsers_UpdatedById",
                table: "DoctorSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_Doctors_DoctorId",
                table: "DoctorSchedules");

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

            migrationBuilder.DropTable(
                name: "DoctorFinancialSettings");

            migrationBuilder.DropTable(
                name: "DoctorFinancialTransactions");

            migrationBuilder.DropTable(
                name: "DoctorMonthlyStatements");

            migrationBuilder.DropTable(
                name: "Notifications",
                schema: "MasterData");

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

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorSchedules",
                table: "DoctorSchedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorRatings",
                table: "DoctorRatings");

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

            migrationBuilder.RenameTable(
                name: "DoctorSchedules",
                newName: "DoctorSchedule");

            migrationBuilder.RenameTable(
                name: "DoctorRatings",
                newName: "DoctorRating");

            migrationBuilder.RenameColumn(
                name: "JobType",
                table: "Staffs",
                newName: "JobTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedules_UpdatedById",
                table: "DoctorSchedule",
                newName: "IX_DoctorSchedule_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedules_DoctorId",
                table: "DoctorSchedule",
                newName: "IX_DoctorSchedule_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorSchedules_CreatedById",
                table: "DoctorSchedule",
                newName: "IX_DoctorSchedule_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRatings_UpdatedById",
                table: "DoctorRating",
                newName: "IX_DoctorRating_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRatings_DoctorId",
                table: "DoctorRating",
                newName: "IX_DoctorRating_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorRatings_CreatedById",
                table: "DoctorRating",
                newName: "IX_DoctorRating_CreatedById");

            migrationBuilder.AlterColumn<string>(
                name: "MedicalServiceName",
                table: "ShiftMedicalServices",
                type: "nvarchar(350)",
                maxLength: 350,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorSchedule",
                table: "DoctorSchedule",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorRating",
                table: "DoctorRating",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "JobTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTypes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_JobTypes_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_JobTypeId",
                table: "Staffs",
                column: "JobTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_JobTypes_CreatedById",
                table: "JobTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_JobTypes_UpdatedById",
                table: "JobTypes",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRating_AspNetUsers_CreatedById",
                table: "DoctorRating",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRating_AspNetUsers_UpdatedById",
                table: "DoctorRating",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorRating_Doctors_DoctorId",
                table: "DoctorRating",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedule_AspNetUsers_CreatedById",
                table: "DoctorSchedule",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedule_AspNetUsers_UpdatedById",
                table: "DoctorSchedule",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedule_Doctors_DoctorId",
                table: "DoctorSchedule",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_JobTypes_JobTypeId",
                table: "Staffs",
                column: "JobTypeId",
                principalTable: "JobTypes",
                principalColumn: "Id");
        }
    }
}
