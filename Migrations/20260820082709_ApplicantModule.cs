using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicantName",
                table: "TestRequests");

            migrationBuilder.AddColumn<string>(
                name: "ApplicantId",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    ApplicantId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ApplicantName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.ApplicantId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_ApplicantId",
                table: "TestRequests",
                column: "ApplicantId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_Applicants_ApplicantId",
                table: "TestRequests",
                column: "ApplicantId",
                principalTable: "Applicants",
                principalColumn: "ApplicantId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_Applicants_ApplicantId",
                table: "TestRequests");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_ApplicantId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "ApplicantId",
                table: "TestRequests");

            migrationBuilder.AddColumn<string>(
                name: "ApplicantName",
                table: "TestRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
