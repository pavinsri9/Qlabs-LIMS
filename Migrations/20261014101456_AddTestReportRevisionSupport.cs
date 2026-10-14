using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddTestReportRevisionSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRevision",
                table: "TestReports",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OriginalReportId",
                table: "TestReports",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevisionSuffix",
                table: "TestReports",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_OriginalReportId",
                table: "TestReports",
                column: "OriginalReportId",
                unique: true,
                filter: "\"OriginalReportId\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_TestReports_TestReports_OriginalReportId",
                table: "TestReports",
                column: "OriginalReportId",
                principalTable: "TestReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestReports_TestReports_OriginalReportId",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_OriginalReportId",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "IsRevision",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "OriginalReportId",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "RevisionSuffix",
                table: "TestReports");
        }
    }
}
