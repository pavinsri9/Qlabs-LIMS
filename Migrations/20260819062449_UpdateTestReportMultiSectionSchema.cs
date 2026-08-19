using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestReportMultiSectionSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportCells_TestReports_ReportId",
                table: "ReportCells");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportColumns_TestReports_ReportId",
                table: "ReportColumns");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportRows_TestReports_ReportId",
                table: "ReportRows");

            migrationBuilder.DropForeignKey(
                name: "FK_TestReports_ReportTemplates_TemplateId",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_TemplateId",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_ReportCells_ReportId",
                table: "ReportCells");

            migrationBuilder.DropIndex(
                name: "IX_ReportCells_ReportRowId_ReportColumnId",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "TestReports");

            migrationBuilder.RenameColumn(
                name: "TemplateVersionUsed",
                table: "TestReports",
                newName: "TestRequestId");

            migrationBuilder.RenameColumn(
                name: "TemplateId",
                table: "TestReports",
                newName: "ApprovedBy");

            migrationBuilder.RenameColumn(
                name: "ReportId",
                table: "ReportRows",
                newName: "TestReportSectionId");

            migrationBuilder.RenameIndex(
                name: "IX_ReportRows_ReportId",
                table: "ReportRows",
                newName: "IX_ReportRows_TestReportSectionId");

            migrationBuilder.RenameColumn(
                name: "ReportId",
                table: "ReportColumns",
                newName: "TestReportSectionId");

            migrationBuilder.RenameIndex(
                name: "IX_ReportColumns_ReportId",
                table: "ReportColumns",
                newName: "IX_ReportColumns_TestReportSectionId");

            migrationBuilder.RenameColumn(
                name: "ReportId",
                table: "ReportCells",
                newName: "TestReportSectionId");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TestReports");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TestReports",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "TestReports",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BarCode",
                table: "TestReports",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "LabLocation",
                table: "TestReports",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "TestReports",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TestReportSections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportId = table.Column<int>(type: "integer", nullable: false),
                    TestId = table.Column<int>(type: "integer", nullable: false),
                    TemplateId = table.Column<int>(type: "integer", nullable: true),
                    TemplateVersionUsed = table.Column<int>(type: "integer", nullable: false),
                    TestName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestReportSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestReportSections_ReportTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "ReportTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestReportSections_TestReports_TestReportId",
                        column: x => x.TestReportId,
                        principalTable: "TestReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestReportSections_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_BarCode",
                table: "TestReports",
                column: "BarCode");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_TestRequestId",
                table: "TestReports",
                column: "TestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_ReportRowId",
                table: "ReportCells",
                column: "ReportRowId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_TestReportSectionId_ReportRowId_ReportColumnId",
                table: "ReportCells",
                columns: new[] { "TestReportSectionId", "ReportRowId", "ReportColumnId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TemplateId",
                table: "TestReportSections",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestId",
                table: "TestReportSections",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestReportId",
                table: "TestReportSections",
                column: "TestReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportCells_TestReportSections_TestReportSectionId",
                table: "ReportCells",
                column: "TestReportSectionId",
                principalTable: "TestReportSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportColumns_TestReportSections_TestReportSectionId",
                table: "ReportColumns",
                column: "TestReportSectionId",
                principalTable: "TestReportSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportRows_TestReportSections_TestReportSectionId",
                table: "ReportRows",
                column: "TestReportSectionId",
                principalTable: "TestReportSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestReports_TestRequests_TestRequestId",
                table: "TestReports",
                column: "TestRequestId",
                principalTable: "TestRequests",
                principalColumn: "TestRequestId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportCells_TestReportSections_TestReportSectionId",
                table: "ReportCells");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportColumns_TestReportSections_TestReportSectionId",
                table: "ReportColumns");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportRows_TestReportSections_TestReportSectionId",
                table: "ReportRows");

            migrationBuilder.DropForeignKey(
                name: "FK_TestReports_TestRequests_TestRequestId",
                table: "TestReports");

            migrationBuilder.DropTable(
                name: "TestReportSections");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_BarCode",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_TestRequestId",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_ReportCells_ReportRowId",
                table: "ReportCells");

            migrationBuilder.DropIndex(
                name: "IX_ReportCells_TestReportSectionId_ReportRowId_ReportColumnId",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "BarCode",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "LabLocation",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "TestReports");

            migrationBuilder.RenameColumn(
                name: "TestRequestId",
                table: "TestReports",
                newName: "TemplateVersionUsed");

            migrationBuilder.RenameColumn(
                name: "ApprovedBy",
                table: "TestReports",
                newName: "TemplateId");

            migrationBuilder.RenameColumn(
                name: "TestReportSectionId",
                table: "ReportRows",
                newName: "ReportId");

            migrationBuilder.RenameIndex(
                name: "IX_ReportRows_TestReportSectionId",
                table: "ReportRows",
                newName: "IX_ReportRows_ReportId");

            migrationBuilder.RenameColumn(
                name: "TestReportSectionId",
                table: "ReportColumns",
                newName: "ReportId");

            migrationBuilder.RenameIndex(
                name: "IX_ReportColumns_TestReportSectionId",
                table: "ReportColumns",
                newName: "IX_ReportColumns_ReportId");

            migrationBuilder.RenameColumn(
                name: "TestReportSectionId",
                table: "ReportCells",
                newName: "ReportId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TestReports",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "TestReports",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_TemplateId",
                table: "TestReports",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_ReportId",
                table: "ReportCells",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_ReportRowId_ReportColumnId",
                table: "ReportCells",
                columns: new[] { "ReportRowId", "ReportColumnId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportCells_TestReports_ReportId",
                table: "ReportCells",
                column: "ReportId",
                principalTable: "TestReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportColumns_TestReports_ReportId",
                table: "ReportColumns",
                column: "ReportId",
                principalTable: "TestReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportRows_TestReports_ReportId",
                table: "ReportRows",
                column: "ReportId",
                principalTable: "TestReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestReports_ReportTemplates_TemplateId",
                table: "TestReports",
                column: "TemplateId",
                principalTable: "ReportTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
