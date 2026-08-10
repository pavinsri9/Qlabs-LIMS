using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddTestStandardModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestStandardId",
                table: "TestRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TestStandards",
                columns: table => new
                {
                    TestStandardId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestStandardName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestStandards", x => x.TestStandardId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_TestStandardId",
                table: "TestRequests",
                column: "TestStandardId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_TestStandards_TestStandardId",
                table: "TestRequests",
                column: "TestStandardId",
                principalTable: "TestStandards",
                principalColumn: "TestStandardId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_TestStandards_TestStandardId",
                table: "TestRequests");

            migrationBuilder.DropTable(
                name: "TestStandards");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_TestStandardId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "TestStandardId",
                table: "TestRequests");
        }
    }
}
