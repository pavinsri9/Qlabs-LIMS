using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTestRequestUnusedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "BuyingOffice",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "FusingSpecification",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "GarmentCareId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "GarmentCareValue",
                table: "TestRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "TestRequests",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuyingOffice",
                table: "TestRequests",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FusingSpecification",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarmentCareId",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GarmentCareValue",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}