using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddDynamicSampleFieldMasterAndSampleDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SampleFieldMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    ApiFieldKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleFieldMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SampleDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportId = table.Column<int>(type: "integer", nullable: false),
                    SampleFieldId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleDetails_SampleFieldMasters_SampleFieldId",
                        column: x => x.SampleFieldId,
                        principalTable: "SampleFieldMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleDetails_TestReports_TestReportId",
                        column: x => x.TestReportId,
                        principalTable: "TestReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SampleFieldCategoryMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SampleFieldId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleFieldCategoryMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleFieldCategoryMappings_SampleFieldMasters_SampleFieldId",
                        column: x => x.SampleFieldId,
                        principalTable: "SampleFieldMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SampleFieldCategoryMappings_TestStages_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "TestStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SampleDetails_SampleFieldId",
                table: "SampleDetails",
                column: "SampleFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleDetails_TestReportId_SampleFieldId",
                table: "SampleDetails",
                columns: new[] { "TestReportId", "SampleFieldId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldCategoryMappings_CategoryId",
                table: "SampleFieldCategoryMappings",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldCategoryMappings_SampleFieldId_CategoryId",
                table: "SampleFieldCategoryMappings",
                columns: new[] { "SampleFieldId", "CategoryId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldMasters_FieldName",
                table: "SampleFieldMasters",
                column: "FieldName",
                unique: true,
                filter: "\"IsDelete\" = false");

            // Seed FIELD_MASTER and SAMPLE_DETAILS Features and Permissions
            migrationBuilder.Sql(@"
DO $$
DECLARE
    master_parent_id INT;
    result_parent_id INT;
    field_master_id INT;
    sample_details_id INT;
    perm_id INT;
    r_id INT;
BEGIN
    SELECT ""Id"" INTO master_parent_id FROM ""Features"" WHERE ""Code"" = 'MASTER' LIMIT 1;
    IF master_parent_id IS NULL THEN
        SELECT 12 INTO master_parent_id;
    END IF;

    SELECT ""Id"" INTO result_parent_id FROM ""Features"" WHERE ""Code"" = 'RESULT' LIMIT 1;
    IF result_parent_id IS NULL THEN
        SELECT 24 INTO result_parent_id;
    END IF;

    -- 1. Insert FIELD_MASTER
    IF NOT EXISTS (SELECT 1 FROM ""Features"" WHERE ""Code"" = 'FIELD_MASTER') THEN
        INSERT INTO ""Features"" (""Code"", ""Name"", ""ParentFeatureId"", ""IsMenu"", ""IsSuperParent"", ""DisplayOrder"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        VALUES ('FIELD_MASTER', 'Sample Field Master', master_parent_id, true, false, 25, true, false, 0, NOW())
        RETURNING ""Id"" INTO field_master_id;
    ELSE
        SELECT ""Id"" INTO field_master_id FROM ""Features"" WHERE ""Code"" = 'FIELD_MASTER';
    END IF;

    -- 2. Insert SAMPLE_DETAILS
    IF NOT EXISTS (SELECT 1 FROM ""Features"" WHERE ""Code"" = 'SAMPLE_DETAILS') THEN
        INSERT INTO ""Features"" (""Code"", ""Name"", ""ParentFeatureId"", ""IsMenu"", ""IsSuperParent"", ""DisplayOrder"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        VALUES ('SAMPLE_DETAILS', 'Sample Details', result_parent_id, false, false, 1, true, false, 0, NOW())
        RETURNING ""Id"" INTO sample_details_id;
    ELSE
        SELECT ""Id"" INTO sample_details_id FROM ""Features"" WHERE ""Code"" = 'SAMPLE_DETAILS';
    END IF;

    -- 3. Add FeaturePermissionTypes (VIEW=1, CREATE=2, EDIT=3, DELETE=4)
    FOR perm_id IN 1..4 LOOP
        IF field_master_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ""FeaturePermissionTypes"" WHERE ""FeatureId"" = field_master_id AND ""PermissionTypeId"" = perm_id) THEN
            INSERT INTO ""FeaturePermissionTypes"" (""FeatureId"", ""PermissionTypeId"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
            VALUES (field_master_id, perm_id, false, 0, NOW());
        END IF;

        IF sample_details_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ""FeaturePermissionTypes"" WHERE ""FeatureId"" = sample_details_id AND ""PermissionTypeId"" = perm_id) THEN
            INSERT INTO ""FeaturePermissionTypes"" (""FeatureId"", ""PermissionTypeId"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
            VALUES (sample_details_id, perm_id, false, 0, NOW());
        END IF;
    END LOOP;

    -- 4. Grant permissions to existing active roles
    FOR r_id IN SELECT ""Id"" FROM ""Roles"" WHERE ""IsDelete"" = false LOOP
        FOR perm_id IN 1..4 LOOP
            IF field_master_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ""RoleFeaturePermissions"" WHERE ""RoleId"" = r_id AND ""FeatureId"" = field_master_id AND ""PermissionTypeId"" = perm_id) THEN
                INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
                VALUES (r_id, field_master_id, perm_id, true, false, 0, NOW());
            END IF;

            IF sample_details_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ""RoleFeaturePermissions"" WHERE ""RoleId"" = r_id AND ""FeatureId"" = sample_details_id AND ""PermissionTypeId"" = perm_id) THEN
                INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
                VALUES (r_id, sample_details_id, perm_id, true, false, 0, NOW());
            END IF;
        END LOOP;
    END LOOP;
END $$;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SampleDetails");

            migrationBuilder.DropTable(
                name: "SampleFieldCategoryMappings");

            migrationBuilder.DropTable(
                name: "SampleFieldMasters");
        }
    }
}
