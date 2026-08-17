using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerDetailsAndColorFatnessToTestRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "TestRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicantName",
                table: "TestRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "TestRequests",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GarmentCareId",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GarmentCareValue",
                table: "TestRequests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ColorFatnesses",
                columns: table => new
                {
                    ColorFatnessId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ColorFatnessName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColorFatnesses", x => x.ColorFatnessId);
                });

            migrationBuilder.CreateTable(
                name: "ColorFatnessTestRequest",
                columns: table => new
                {
                    ColorFatnessesColorFatnessId = table.Column<int>(type: "integer", nullable: false),
                    TestRequestId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColorFatnessTestRequest", x => new { x.ColorFatnessesColorFatnessId, x.TestRequestId });
                    table.ForeignKey(
                        name: "FK_ColorFatnessTestRequest_ColorFatnesses_ColorFatnessesColorF~",
                        column: x => x.ColorFatnessesColorFatnessId,
                        principalTable: "ColorFatnesses",
                        principalColumn: "ColorFatnessId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColorFatnessTestRequest_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ColorFatnessTestRequest_TestRequestId",
                table: "ColorFatnessTestRequest",
                column: "TestRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColorFatnessTestRequest");

            migrationBuilder.DropTable(
                name: "ColorFatnesses");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "GarmentCareId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "GarmentCareValue",
                table: "TestRequests");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "TestRequests",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicantName",
                table: "TestRequests",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "TestRequests",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
