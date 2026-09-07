using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddTestMethodModuleAndTemplateNoteAndReportTestMethod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestMethodId",
                table: "TestReports",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ReportTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TestMethods",
                columns: table => new
                {
                    TestMethodId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestStandardId = table.Column<int>(type: "integer", nullable: false),
                    TestMethodName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestMethods", x => x.TestMethodId);
                    table.ForeignKey(
                        name: "FK_TestMethods_TestStandards_TestStandardId",
                        column: x => x.TestStandardId,
                        principalTable: "TestStandards",
                        principalColumn: "TestStandardId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_TestMethodId",
                table: "TestReports",
                column: "TestMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_TestMethods_TestStandardId",
                table: "TestMethods",
                column: "TestStandardId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestReports_TestMethods_TestMethodId",
                table: "TestReports",
                column: "TestMethodId",
                principalTable: "TestMethods",
                principalColumn: "TestMethodId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestReports_TestMethods_TestMethodId",
                table: "TestReports");

            migrationBuilder.DropTable(
                name: "TestMethods");

            migrationBuilder.DropIndex(
                name: "IX_TestReports_TestMethodId",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "TestMethodId",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "ReportTemplates");
        }
    }
}
