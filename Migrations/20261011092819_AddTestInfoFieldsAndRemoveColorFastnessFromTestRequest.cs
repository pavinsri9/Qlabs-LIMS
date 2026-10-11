using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddTestInfoFieldsAndRemoveColorFastnessFromTestRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColorFastnessTestRequest");

            migrationBuilder.AddColumn<string>(
                name: "FusingDuration",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FusingMachineNo",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FusingPressure",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FusingTemperature",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfWashes",
                table: "TestRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestStageId",
                table: "TestRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WashLaunderingTemperature",
                table: "TestRequests",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_TestStageId",
                table: "TestRequests",
                column: "TestStageId");

            migrationBuilder.Sql(@"
                DO $$
                DECLARE first_stage_id integer;
                BEGIN
                    SELECT ""Id"" INTO first_stage_id FROM ""TestStages"" WHERE NOT ""IsDelete"" LIMIT 1;
                    IF first_stage_id IS NULL THEN
                          INSERT INTO ""TestStages"" (""Name"", ""IsActive"", ""CreatedDate"", ""IsDelete"")
                        VALUES ('Development', true, NOW(), false)
                        RETURNING ""Id"" INTO first_stage_id;
                    END IF;
                    UPDATE ""TestRequests"" SET ""TestStageId"" = first_stage_id WHERE ""TestStageId"" = 0;
                END $$;
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_TestRequests_TestStages_TestStageId",
                table: "TestRequests",
                column: "TestStageId",
                principalTable: "TestStages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestRequests_TestStages_TestStageId",
                table: "TestRequests");

            migrationBuilder.DropIndex(
                name: "IX_TestRequests_TestStageId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "FusingDuration",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "FusingMachineNo",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "FusingPressure",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "FusingTemperature",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "NumberOfWashes",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "TestStageId",
                table: "TestRequests");

            migrationBuilder.DropColumn(
                name: "WashLaunderingTemperature",
                table: "TestRequests");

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
    }
}
