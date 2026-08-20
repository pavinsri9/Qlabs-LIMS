using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class PKIdAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop foreign key and primary key
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_Applicants_ApplicantId",
                table: "TestRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Applicants",
                table: "Applicants");

            // 2. Alter column types with explicit USING clause
            migrationBuilder.Sql(@"
                ALTER TABLE ""TestRequests"" 
                ALTER COLUMN ""ApplicantId"" TYPE integer 
                USING NULLIF(""ApplicantId"", '')::integer;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE ""Applicants"" 
                ALTER COLUMN ""ApplicantId"" TYPE integer 
                USING NULLIF(""ApplicantId"", '')::integer;
            ");

            // 3. Add Identity annotation to PK
            migrationBuilder.AlterColumn<int>(
                name: "ApplicantId",
                table: "Applicants",
                type: "integer",
                nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            // 4. Recreate Primary Key and Foreign Key
            migrationBuilder.AddPrimaryKey(
                name: "PK_Applicants",
                table: "Applicants",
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
            // Reverse actions if needed
        }
    }
}
