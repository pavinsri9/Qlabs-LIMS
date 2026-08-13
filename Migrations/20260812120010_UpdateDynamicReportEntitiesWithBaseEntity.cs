using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDynamicReportEntitiesWithBaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ReportCells");

            // PostgreSQL cannot auto-cast varchar → integer; USING clause is required.
            migrationBuilder.Sql(
                "ALTER TABLE \"TestReports\" ALTER COLUMN \"CreatedBy\" TYPE integer USING \"CreatedBy\"::integer;");

            migrationBuilder.Sql(
                "ALTER TABLE \"TestReports\" ALTER COLUMN \"CreatedBy\" SET NOT NULL;");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TestReports",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "TestReports",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "TestReports",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TestReports",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TemplateRows",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TemplateRows",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "TemplateRows",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "TemplateRows",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TemplateRows",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TemplateColumns",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TemplateColumns",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "TemplateColumns",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "TemplateColumns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TemplateColumns",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ReportTemplates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ReportTemplates",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "ReportTemplates",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "ReportTemplates",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ReportTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ReportRows",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ReportRows",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "ReportRows",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "ReportRows",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ReportRows",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ReportColumns",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ReportColumns",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "ReportColumns",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "ReportColumns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ReportColumns",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ReportCells",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ReportCells",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "ReportCells",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "ReportCells",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ReportCells",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TestReports");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TemplateRows");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TemplateRows");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "TemplateRows");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "TemplateRows");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TemplateRows");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TemplateColumns");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TemplateColumns");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "TemplateColumns");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "TemplateColumns");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TemplateColumns");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ReportTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ReportRows");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ReportRows");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "ReportRows");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "ReportRows");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ReportRows");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ReportColumns");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "ReportCells");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ReportCells");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "TestReports",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "TestReports",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "TestReports",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ReportTemplates",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ReportTemplates",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ReportCells",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");
        }
    }
}
