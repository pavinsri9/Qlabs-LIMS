using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestRequestJobFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SelectedColor",
                table: "TestRequests",
                newName: "JobNoId");

            migrationBuilder.AddColumn<int>(
                name: "FabricId",
                table: "TestRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "TestRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FabricId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "TestRequests");

            migrationBuilder.RenameColumn(
                name: "JobNoId",
                table: "TestRequests",
                newName: "SelectedColor");
        }
    }
}
