using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleColorDescriptionAndPrintTypeFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrintType",
                table: "TestRequests");

            migrationBuilder.AddColumn<int>(
                name: "PrintTypeId",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleColor",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleDescription",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_PrintTypeId",
                table: "TestRequests",
                column: "PrintTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_PrintTypes_PrintTypeId",
                table: "TestRequests",
                column: "PrintTypeId",
                principalTable: "PrintTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_PrintTypes_PrintTypeId",
                table: "TestRequests");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_PrintTypeId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "PrintTypeId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "SampleColor",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "SampleDescription",
                table: "TestRequests");

            migrationBuilder.AddColumn<string>(
                name: "PrintType",
                table: "TestRequests",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
