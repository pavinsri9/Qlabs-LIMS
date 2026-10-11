using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddReferenceTestRequestIdToTestRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReferenceTestRequestId",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_ReferenceTestRequestId",
                table: "TestRequests",
                column: "ReferenceTestRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_TestRequests_ReferenceTestRequestId",
                table: "TestRequests",
                column: "ReferenceTestRequestId",
                principalTable: "TestRequests",
                principalColumn: "TestRequestId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_TestRequests_ReferenceTestRequestId",
                table: "TestRequests");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_ReferenceTestRequestId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "ReferenceTestRequestId",
                table: "TestRequests");
        }
    }
}
