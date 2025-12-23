using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorFinancialSetting : Migration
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorSchedule",
                table: "DoctorSchedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorRating",
                table: "DoctorRating");

            migrationBuilder.RenameTable(
                name: "DoctorSchedule",
                newName: "DoctorSchedules");

            migrationBuilder.RenameTable(
                name: "DoctorRating",
                newName: "DoctorRatings");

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

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_CreatedById",
                table: "DoctorFinancialSettings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorFinancialSettings_DoctorId",
                table: "DoctorFinancialSettings",
                column: "DoctorId");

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
                name: "FK_DoctorSchedules_AspNetUsers_CreatedById",
                table: "DoctorSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_AspNetUsers_UpdatedById",
                table: "DoctorSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_Doctors_DoctorId",
                table: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "DoctorFinancialSettings");

            migrationBuilder.DropTable(
                name: "DoctorFinancialTransactions");

            migrationBuilder.DropTable(
                name: "DoctorMonthlyStatements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorSchedules",
                table: "DoctorSchedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorRatings",
                table: "DoctorRatings");

            migrationBuilder.RenameTable(
                name: "DoctorSchedules",
                newName: "DoctorSchedule");

            migrationBuilder.RenameTable(
                name: "DoctorRatings",
                newName: "DoctorRating");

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorSchedule",
                table: "DoctorSchedule",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorRating",
                table: "DoctorRating",
                column: "Id");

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
        }
    }
}
