using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddLabLocationIdToTestReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LabLocation",
                table: "TestReports");

            migrationBuilder.AddColumn<int>(
                name: "LabLocationId",
                table: "TestReports",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_LabLocationId",
                table: "TestReports",
                column: "LabLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestReports_LabLocations_LabLocationId",
                table: "TestReports",
                column: "LabLocationId",
                principalTable: "LabLocations",
                principalColumn: "LabLocationId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestReports_LabLocations_LabLocationId",
                table: "TestReports");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_LabLocationId",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "LabLocationId",
                table: "TestReports");

            migrationBuilder.AddColumn<int>(
                name: "LabLocation",
                table: "TestReports",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
