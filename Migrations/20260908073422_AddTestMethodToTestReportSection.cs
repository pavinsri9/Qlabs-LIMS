using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddTestMethodToTestReportSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestMethodId",
                table: "TestReportSections",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestMethodId",
                table: "TestReportSections",
                column: "TestMethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestReportSections_TestMethods_TestMethodId",
                table: "TestReportSections",
                column: "TestMethodId",
                principalTable: "TestMethods",
                principalColumn: "TestMethodId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestReportSections_TestMethods_TestMethodId",
                table: "TestReportSections");

            migrationBuilder.DropIndex(
                name: "IX_TestReportSections_TestMethodId",
                table: "TestReportSections");

            migrationBuilder.DropColumn(
                name: "TestMethodId",
                table: "TestReportSections");
        }
    }
}
