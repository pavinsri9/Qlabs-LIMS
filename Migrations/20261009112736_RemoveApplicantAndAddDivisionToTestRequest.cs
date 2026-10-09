using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class RemoveApplicantAndAddDivisionToTestRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_Applicants_ApplicantId",
                table: "TestRequests");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.RenameColumn(
                name: "ApplicantId",
                table: "TestRequests",
                newName: "DivisionId");

            migrationBuilder.RenameIndex(
                name: "IX_TestRequests_ApplicantId",
                table: "TestRequests",
                newName: "IX_TestRequests_DivisionId");

            // Copy UserBioId to ApplicantBioId if UserBioId exists, otherwise rename
            migrationBuilder.RenameColumn(
                name: "UserBioId",
                table: "TestRequests",
                newName: "ApplicantBioId");

            // Clear any orphan division ids that do not exist in Divisions table
            migrationBuilder.Sql(@"
                UPDATE ""TestRequests""
                SET ""DivisionId"" = NULL
                WHERE ""DivisionId"" IS NOT NULL 
                  AND ""DivisionId"" NOT IN (SELECT ""DivisionId"" FROM ""Divisions"");
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_Divisions_DivisionId",
                table: "TestRequests",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_Divisions_DivisionId",
                table: "TestRequests");

            migrationBuilder.RenameColumn(
                name: "ApplicantBioId",
                table: "TestRequests",
                newName: "UserBioId");

            migrationBuilder.RenameColumn(
                name: "DivisionId",
                table: "TestRequests",
                newName: "ApplicantId");

            migrationBuilder.RenameIndex(
                name: "IX_TestRequests_DivisionId",
                table: "TestRequests",
                newName: "IX_TestRequests_ApplicantId");

            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    ApplicantId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ApplicantName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ContactNumber = table.Column<string>(type: "text", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.ApplicantId);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_Applicants_ApplicantId",
                table: "TestRequests",
                column: "ApplicantId",
                principalTable: "Applicants",
                principalColumn: "ApplicantId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
