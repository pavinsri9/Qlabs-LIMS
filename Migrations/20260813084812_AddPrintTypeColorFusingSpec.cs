using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddPrintTypeColorFusingSpec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FusingSpecification",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrintColor",
                table: "TestRequests",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrintType",
                table: "TestRequests",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);
        }

        // /// <inheritdoc />
        // protected override void Down(MigrationBuilder migrationBuilder)
        // {
        //     migrationBuilder.DropColumn(
        //         name: "FusingSpecification",
        //         table: "TestRequests");

        //     migrationBuilder.DropColumn(
        //         name: "PrintColor",
        //         table: "TestRequests");

        //     migrationBuilder.DropColumn(
        //         name: "PrintType",
        //         table: "TestRequests");
        // }
    }
}
