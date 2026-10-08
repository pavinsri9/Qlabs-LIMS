using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class RenameFacilityTypeToDivision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "FacilityTypes",
                newName: "Divisions");

            migrationBuilder.RenameColumn(
                table: "Divisions",
                name: "FacilityTypeId",
                newName: "DivisionId");

            migrationBuilder.RenameColumn(
                table: "Divisions",
                name: "Facility",
                newName: "Category");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                table: "Divisions",
                name: "Category",
                newName: "Facility");

            migrationBuilder.RenameColumn(
                table: "Divisions",
                name: "DivisionId",
                newName: "FacilityTypeId");

            migrationBuilder.RenameTable(
                name: "Divisions",
                newName: "FacilityTypes");
        }
    }
}
