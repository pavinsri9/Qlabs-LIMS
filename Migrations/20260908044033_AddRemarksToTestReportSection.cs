using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddRemarksToTestReportSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "TestReportSections",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "TestReportSections");
        }
    }
}
