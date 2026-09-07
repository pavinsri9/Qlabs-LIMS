using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddShortCodeToLabLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShortCode",
                table: "LabLocations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortCode",
                table: "LabLocations");
        }
    }
}
