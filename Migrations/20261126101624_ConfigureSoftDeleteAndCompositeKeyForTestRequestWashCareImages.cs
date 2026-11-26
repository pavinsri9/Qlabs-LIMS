using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureSoftDeleteAndCompositeKeyForTestRequestWashCareImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TestRequestWashCareImages",
                table: "TestRequestWashCareImages");

            migrationBuilder.DropIndex(
                name: "IX_TestRequestWashCareImages_TestRequestId",
                table: "TestRequestWashCareImages");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "TestRequestWashCareImages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestRequestWashCareImages",
                table: "TestRequestWashCareImages",
                columns: new[] { "TestRequestId", "ImageFileName" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TestRequestWashCareImages",
                table: "TestRequestWashCareImages");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "TestRequestWashCareImages",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestRequestWashCareImages",
                table: "TestRequestWashCareImages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestWashCareImages_TestRequestId",
                table: "TestRequestWashCareImages",
                column: "TestRequestId");
        }
    }
}
