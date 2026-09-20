using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class AddPolicyBasedRbacSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PermissionTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Features",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ParentFeatureId = table.Column<int>(type: "integer", nullable: true),
                    IsMenu = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Features", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Features_Features_ParentFeatureId",
                        column: x => x.ParentFeatureId,
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleFeaturePermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    FeatureId = table.Column<int>(type: "integer", nullable: false),
                    PermissionTypeId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleFeaturePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleFeaturePermissions_Features_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleFeaturePermissions_PermissionTypes_PermissionTypeId",
                        column: x => x.PermissionTypeId,
                        principalTable: "PermissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleFeaturePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Features_Code",
                table: "Features",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Features_ParentFeatureId",
                table: "Features",
                column: "ParentFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionTypes_Code",
                table: "PermissionTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_FeatureId",
                table: "RoleFeaturePermissions",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_PermissionTypeId",
                table: "RoleFeaturePermissions",
                column: "PermissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_RoleId",
                table: "RoleFeaturePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_RoleId_FeatureId_PermissionTypeId",
                table: "RoleFeaturePermissions",
                columns: new[] { "RoleId", "FeatureId", "PermissionTypeId" },
                unique: true);

            // Seed initial master PermissionTypes
            var now = DateTime.UtcNow;
            migrationBuilder.InsertData(
                table: "PermissionTypes",
                columns: new[] { "Id", "Code", "Name", "IsActive", "IsDelete", "CreatedBy", "CreatedDate" },
                values: new object[,]
                {
                    { 1, "VIEW", "View", true, false, 0, now },
                    { 2, "CREATE", "Create", true, false, 0, now },
                    { 3, "EDIT", "Edit", true, false, 0, now },
                    { 4, "DELETE", "Delete", true, false, 0, now },
                    { 5, "EXPORT", "Export", true, false, 0, now },
                    { 6, "DOWNLOAD", "Download", true, false, 0, now },
                    { 7, "APPROVE", "Approve", true, false, 0, now },
                    { 8, "REJECT", "Reject", true, false, 0, now },
                    { 9, "PRINT", "Print", true, false, 0, now },
                    { 10, "PREVIEW", "Preview", true, false, 0, now }
                });

            // Advance PermissionTypes sequence
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('\"PermissionTypes\"', 'Id'), 10, true);");

            // Migrate data from Menus and MenuRoleMaps if they exist and contain records
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Menus') THEN
        INSERT INTO ""Features"" (""Id"", ""Code"", ""Name"", ""ParentFeatureId"", ""IsMenu"", ""DisplayOrder"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"", ""UpdatedBy"", ""UpdateDate"")
        SELECT 
            ""MenuId"", 
            UPPER(REPLACE(REPLACE(TRIM(""MenuName""), ' ', '_'), '-', '_')), 
            ""MenuName"", 
            ""ParentId"", 
            true, 
            ""DisplayOrder"", 
            ""IsActive"", 
            ""IsDelete"", 
            ""CreatedBy"", 
            ""CreatedDate"", 
            ""UpdatedBy"", 
            ""UpdateDate""
        FROM ""Menus""
        ON CONFLICT (""Id"") DO NOTHING;
        
        PERFORM setval(pg_get_serial_sequence('""Features""', 'Id'), COALESCE((SELECT MAX(""Id"") FROM ""Features""), 1), true);
    END IF;

    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'MenuRoleMaps') THEN
        -- VIEW
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 1, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE (m.""IsView"" = true OR m.""IsRead"" = true)
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- CREATE
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 2, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsAdd"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- EDIT
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 3, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsEdit"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- DELETE
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 4, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""Delete"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- APPROVE
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 7, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsApproval"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- REJECT
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 8, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsReject"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- DOWNLOAD
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 6, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsDownload"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- PRINT
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 9, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsPrint"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;

        -- PREVIEW
        INSERT INTO ""RoleFeaturePermissions"" (""RoleId"", ""FeatureId"", ""PermissionTypeId"", ""IsActive"", ""IsDelete"", ""CreatedBy"", ""CreatedDate"")
        SELECT m.""RoleId"", m.""MenuId"", 10, m.""IsActive"", m.""IsDelete"", m.""CreatedBy"", m.""CreatedDate""
        FROM ""MenuRoleMaps"" m
        WHERE m.""IsPerview"" = true
        ON CONFLICT (""RoleId"", ""FeatureId"", ""PermissionTypeId"") DO NOTHING;
    END IF;
END $$;
");

            // Drop old tables safely after migration
            migrationBuilder.DropTable(name: "MenuRoleMaps");
            migrationBuilder.DropTable(name: "Menus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleFeaturePermissions");

            migrationBuilder.DropTable(
                name: "Features");

            migrationBuilder.DropTable(
                name: "PermissionTypes");

            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    MenuId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ControllerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    MenuName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ParentId = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.MenuId);
                });

            migrationBuilder.CreateTable(
                name: "MenuRoleMaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MenuId = table.Column<int>(type: "integer", nullable: false),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Delete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsAdd = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsApproval = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsDownload = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsEdit = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsPerview = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsPrint = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsReject = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsView = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuRoleMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuRoleMaps_Menus_MenuId",
                        column: x => x.MenuId,
                        principalTable: "Menus",
                        principalColumn: "MenuId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MenuRoleMaps_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuRoleMaps_MenuId",
                table: "MenuRoleMaps",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuRoleMaps_RoleId_MenuId",
                table: "MenuRoleMaps",
                columns: new[] { "RoleId", "MenuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Menus_ParentId",
                table: "Menus",
                column: "ParentId");
        }
    }
}
