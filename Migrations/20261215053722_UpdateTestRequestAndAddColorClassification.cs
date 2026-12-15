using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTestRequestAndAddColorClassification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "SampleDescription",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.AddColumn<int>(
                name: "ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConcernAddressId",
                schema: "qlabs",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConcernId",
                schema: "qlabs",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ColorClassifications",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClassificationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColorClassifications", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests",
                column: "ColorClassificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_ColorClassifications_ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests",
                column: "ColorClassificationId",
                principalSchema: "qlabs",
                principalTable: "ColorClassifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_ColorClassifications_ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.DropTable(
                name: "ColorClassifications",
                schema: "qlabs");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "ColorClassificationId",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "ConcernAddressId",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "ConcernId",
                schema: "qlabs",
                table: "TestRequests");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "qlabs",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleDescription",
                schema: "qlabs",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
