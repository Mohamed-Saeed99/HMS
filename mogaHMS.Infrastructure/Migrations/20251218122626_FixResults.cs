using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaHMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PerformedOn",
                table: "RadiologyResults");

            migrationBuilder.DropColumn(
                name: "ReferenceRange",
                table: "LabResults");

            migrationBuilder.RenameColumn(
                name: "Report",
                table: "RadiologyResults",
                newName: "Recommendations");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "RadiologyResults",
                newName: "Diagnosis");

            migrationBuilder.RenameColumn(
                name: "Unit",
                table: "LabResults",
                newName: "Recommendations");

            migrationBuilder.RenameColumn(
                name: "ResultValue",
                table: "LabResults",
                newName: "Diagnosis");

            migrationBuilder.AddColumn<bool>(
                name: "IsAbnormal",
                table: "RadiologyResults",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResultDate",
                table: "RadiologyResults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<DateTime>(
                name: "ResultDate",
                table: "LabResults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "LabResultAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabResultId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabResultAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabResultAttachments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LabResultAttachments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LabResultAttachments_LabResults_LabResultId",
                        column: x => x.LabResultId,
                        principalTable: "LabResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RadiologyResultAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RadiologyResultId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadiologyResultAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadiologyResultAttachments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyResultAttachments_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RadiologyResultAttachments_RadiologyResults_RadiologyResultId",
                        column: x => x.RadiologyResultId,
                        principalTable: "RadiologyResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabResultAttachments_CreatedById",
                table: "LabResultAttachments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultAttachments_LabResultId",
                table: "LabResultAttachments",
                column: "LabResultId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultAttachments_UpdatedById",
                table: "LabResultAttachments",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyResultAttachments_CreatedById",
                table: "RadiologyResultAttachments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyResultAttachments_RadiologyResultId",
                table: "RadiologyResultAttachments",
                column: "RadiologyResultId");

            migrationBuilder.CreateIndex(
                name: "IX_RadiologyResultAttachments_UpdatedById",
                table: "RadiologyResultAttachments",
                column: "UpdatedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LabResultAttachments");

            migrationBuilder.DropTable(
                name: "RadiologyResultAttachments");

            migrationBuilder.DropColumn(
                name: "IsAbnormal",
                table: "RadiologyResults");

            migrationBuilder.DropColumn(
                name: "ResultDate",
                table: "RadiologyResults");

            migrationBuilder.RenameColumn(
                name: "Recommendations",
                table: "RadiologyResults",
                newName: "Report");

            migrationBuilder.RenameColumn(
                name: "Diagnosis",
                table: "RadiologyResults",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "Recommendations",
                table: "LabResults",
                newName: "Unit");

            migrationBuilder.RenameColumn(
                name: "Diagnosis",
                table: "LabResults",
                newName: "ResultValue");

            migrationBuilder.AddColumn<DateTime>(
                name: "PerformedOn",
                table: "RadiologyResults",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ResultDate",
                table: "LabResults",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceRange",
                table: "LabResults",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
