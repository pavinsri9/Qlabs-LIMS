using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesToTestRequestBarCodeAndJobNo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_BarCode",
                table: "TestRequests",
                column: "BarCode");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_JobNo",
                table: "TestRequests",
                column: "JobNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TestRequests_BarCode",
                table: "TestRequests");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_JobNo",
                table: "TestRequests");
        }
    }
}
