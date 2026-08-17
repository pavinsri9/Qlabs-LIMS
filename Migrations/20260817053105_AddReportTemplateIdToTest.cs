using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddReportTemplateIdToTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReportTemplateId",
                table: "Tests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tests_ReportTemplateId",
                table: "Tests",
                column: "ReportTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tests_ReportTemplates_ReportTemplateId",
                table: "Tests",
                column: "ReportTemplateId",
                principalTable: "ReportTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tests_ReportTemplates_ReportTemplateId",
                table: "Tests");

            migrationBuilder.DropIndex(
                name: "IX_Tests_ReportTemplateId",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "ReportTemplateId",
                table: "Tests");
        }
    }
}
