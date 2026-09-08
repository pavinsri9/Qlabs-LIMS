using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddControllerNameToMenuAndCrudFlagsToMenuRoleMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ControllerName",
                table: "Menus",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Delete",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdd",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproval",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDownload",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEdit",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPerview",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrint",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReject",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsView",
                table: "MenuRoleMaps",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ControllerName",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "Delete",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsAdd",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsApproval",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsDownload",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsEdit",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsPerview",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsPrint",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsReject",
                table: "MenuRoleMaps");

            migrationBuilder.DropColumn(
                name: "IsView",
                table: "MenuRoleMaps");
        }
    }
}
