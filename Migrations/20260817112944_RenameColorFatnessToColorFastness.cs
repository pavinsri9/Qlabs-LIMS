using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class RenameColorFatnessToColorFastness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColorFatnessTestRequest");

            migrationBuilder.DropTable(
                name: "ColorFatnesses");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ApplicantName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ContactNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "ColorFastnesses",
                columns: table => new
                {
                    ColorFastnessId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ColorFastnessName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColorFastnesses", x => x.ColorFastnessId);
                });

            migrationBuilder.CreateTable(
                name: "ColorFastnessTestRequest",
                columns: table => new
                {
                    ColorFastnessesColorFastnessId = table.Column<int>(type: "integer", nullable: false),
                    TestRequestId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColorFastnessTestRequest", x => new { x.ColorFastnessesColorFastnessId, x.TestRequestId });
                    table.ForeignKey(
                        name: "FK_ColorFastnessTestRequest_ColorFastnesses_ColorFastnessesCol~",
                        column: x => x.ColorFastnessesColorFastnessId,
                        principalTable: "ColorFastnesses",
                        principalColumn: "ColorFastnessId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColorFastnessTestRequest_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ColorFastnessTestRequest_TestRequestId",
                table: "ColorFastnessTestRequest",
                column: "TestRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColorFastnessTestRequest");

            migrationBuilder.DropTable(
                name: "ColorFastnesses");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicantName",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContactNumber",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ColorFatnesses",
                columns: table => new
                {
                    ColorFatnessId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ColorFatnessName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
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
    }
}
