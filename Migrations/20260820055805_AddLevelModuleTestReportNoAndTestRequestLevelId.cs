using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddLevelModuleTestReportNoAndTestRequestLevelId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LevelId",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestReportNo",
                table: "TestReports",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Levels",
                columns: table => new
                {
                    LevelId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LevelName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Levels", x => x.LevelId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_LevelId",
                table: "TestRequests",
                column: "LevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_Levels_LevelId",
                table: "TestRequests",
                column: "LevelId",
                principalTable: "Levels",
                principalColumn: "LevelId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        //     migrationBuilder.DropForeignKey(
        //         name: "FK_TestRequests_Levels_LevelId",
        //         table: "TestRequests");

        //     migrationBuilder.DropTable(
        //         name: "Levels");

        //     migrationBuilder.DropIndex(
        //         name: "IX_TestRequests_LevelId",
        //         table: "TestRequests");

        //     migrationBuilder.DropColumn(
        //         name: "LevelId",
        //         table: "TestRequests");

        //     migrationBuilder.DropColumn(
        //         name: "TestReportNo",
        //         table: "TestReports");
        }
    }
}
