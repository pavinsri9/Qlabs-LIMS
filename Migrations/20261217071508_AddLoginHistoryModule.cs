using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginHistoryModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoginHistories",
                schema: "qlabs",
                columns: table => new
                {
                    LoginHistoryId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsersId = table.Column<int>(type: "integer", nullable: false),
                    UserBioId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LoginDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LogoutDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogoutType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SystemIP = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginHistories", x => x.LoginHistoryId);
                    table.ForeignKey(
                        name: "FK_LoginHistories_Users_UsersId",
                        column: x => x.UsersId,
                        principalSchema: "qlabs",
                        principalTable: "Users",
                        principalColumn: "UsersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_LoginDateTime",
                schema: "qlabs",
                table: "LoginHistories",
                column: "LoginDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_LogoutDateTime",
                schema: "qlabs",
                table: "LoginHistories",
                column: "LogoutDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_UserBioId",
                schema: "qlabs",
                table: "LoginHistories",
                column: "UserBioId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_UsersId",
                schema: "qlabs",
                table: "LoginHistories",
                column: "UsersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginHistories",
                schema: "qlabs");
        }
    }
}
