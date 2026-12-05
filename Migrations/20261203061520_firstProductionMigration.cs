using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qlabs.Migrations
{
    /// <inheritdoc />
    public partial class firstProductionMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "qlabs");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                schema: "qlabs",
                columns: table => new
                {
                    AuditLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserBioId = table.Column<int>(type: "integer", nullable: false),
                    Screen = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogId);
                });

            migrationBuilder.CreateTable(
                name: "ColorFastnesses",
                schema: "qlabs",
                columns: table => new
                {
                    ColorFastnessId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ColorFastnessName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                name: "CustomerReviews",
                schema: "qlabs",
                columns: table => new
                {
                    CustomerReviewId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Review = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerReviews", x => x.CustomerReviewId);
                });

            migrationBuilder.CreateTable(
                name: "Divisions",
                schema: "qlabs",
                columns: table => new
                {
                    DivisionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Category = table.Column<string>(type: "text", nullable: false),
                    BioId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ContactPerson = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Divisions", x => x.DivisionId);
                });

            migrationBuilder.CreateTable(
                name: "Features",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ParentFeatureId = table.Column<int>(type: "integer", nullable: true),
                    IsMenu = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsSuperParent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: true),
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
                        principalSchema: "qlabs",
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabLocations",
                schema: "qlabs",
                columns: table => new
                {
                    LabLocationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LabName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ShortCode = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    ConcernId = table.Column<int>(type: "integer", nullable: false),
                    ConcernAddressId = table.Column<int>(type: "integer", nullable: false),
                    Email = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Mobile = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabLocations", x => x.LabLocationId);
                });

            migrationBuilder.CreateTable(
                name: "Levels",
                schema: "qlabs",
                columns: table => new
                {
                    LevelId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LevelName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Levels", x => x.LevelId);
                });

            migrationBuilder.CreateTable(
                name: "PermissionTypes",
                schema: "qlabs",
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
                name: "PrintTypes",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PrintTyp = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportTemplates",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Note = table.Column<string>(type: "text", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "qlabs",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "SampleFieldMasters",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    ApiFieldKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsEditable = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                name: "SampleTypes",
                schema: "qlabs",
                columns: table => new
                {
                    SampleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SampleName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleTypes", x => x.SampleId);
                });

            migrationBuilder.CreateTable(
                name: "TestStages",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestStages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestStandards",
                schema: "qlabs",
                columns: table => new
                {
                    TestStandardId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestStandardName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestStandards", x => x.TestStandardId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "qlabs",
                columns: table => new
                {
                    UsersId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserBioId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UserPassword = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UsersId);
                });

            migrationBuilder.CreateTable(
                name: "WashCareInstructions",
                schema: "qlabs",
                columns: table => new
                {
                    WashCareInstructionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupId = table.Column<int>(type: "integer", nullable: false),
                    WashCareInstructionName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WashCareInstructions", x => x.WashCareInstructionId);
                });

            migrationBuilder.CreateTable(
                name: "FeaturePermissionTypes",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeatureId = table.Column<int>(type: "integer", nullable: false),
                    PermissionTypeId = table.Column<int>(type: "integer", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturePermissionTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturePermissionTypes_Features_FeatureId",
                        column: x => x.FeatureId,
                        principalSchema: "qlabs",
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeaturePermissionTypes_PermissionTypes_PermissionTypeId",
                        column: x => x.PermissionTypeId,
                        principalSchema: "qlabs",
                        principalTable: "PermissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TemplateColumns",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TemplateId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DataType = table.Column<string>(type: "text", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemplateColumns_ReportTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "qlabs",
                        principalTable: "ReportTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TemplateRows",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TemplateId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateRows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemplateRows_ReportTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "qlabs",
                        principalTable: "ReportTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    ReportTemplateId = table.Column<int>(type: "integer", nullable: true),
                    CategoryId = table.Column<int>(type: "integer", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tests_ReportTemplates_ReportTemplateId",
                        column: x => x.ReportTemplateId,
                        principalSchema: "qlabs",
                        principalTable: "ReportTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RoleFeaturePermissions",
                schema: "qlabs",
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
                        principalSchema: "qlabs",
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleFeaturePermissions_PermissionTypes_PermissionTypeId",
                        column: x => x.PermissionTypeId,
                        principalSchema: "qlabs",
                        principalTable: "PermissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleFeaturePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "qlabs",
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SampleFieldCategoryMappings",
                schema: "qlabs",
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
                        principalSchema: "qlabs",
                        principalTable: "SampleFieldMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SampleFieldCategoryMappings_TestStages_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "qlabs",
                        principalTable: "TestStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestMethods",
                schema: "qlabs",
                columns: table => new
                {
                    TestMethodId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestStandardId = table.Column<int>(type: "integer", nullable: false),
                    TestMethodName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestMethods", x => x.TestMethodId);
                    table.ForeignKey(
                        name: "FK_TestMethods_TestStandards_TestStandardId",
                        column: x => x.TestStandardId,
                        principalSchema: "qlabs",
                        principalTable: "TestStandards",
                        principalColumn: "TestStandardId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequests",
                schema: "qlabs",
                columns: table => new
                {
                    TestRequestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    SampleTypeId = table.Column<int>(type: "integer", nullable: false),
                    TestStandardId = table.Column<int>(type: "integer", nullable: false),
                    TestStageId = table.Column<int>(type: "integer", nullable: false),
                    LevelId = table.Column<int>(type: "integer", nullable: true),
                    ApplicantBioId = table.Column<int>(type: "integer", nullable: false),
                    DivisionId = table.Column<int>(type: "integer", nullable: true),
                    ContactPersonName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FmName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ContactNumber = table.Column<long>(type: "bigint", nullable: true),
                    BarCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TestReportNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    JobId = table.Column<int>(type: "integer", nullable: false),
                    JobNoId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FabricId = table.Column<int>(type: "integer", nullable: false),
                    JobNo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    EndUse = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Counts = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Dia = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    DcNo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Size = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Lot = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Destination = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Others = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PrintTypeId = table.Column<int>(type: "integer", nullable: true),
                    PrintColor = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    SampleColor = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SampleDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ServiceTime = table.Column<int>(type: "integer", nullable: false),
                    RequireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RequireTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    IsSampleReturn = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ReceivedUserBioId = table.Column<int>(type: "integer", nullable: false),
                    ReceivedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NumberOfWashes = table.Column<int>(type: "integer", nullable: true),
                    WashLaunderingTemperature = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FusingTemperature = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FusingDuration = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FusingPressure = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FusingMachineNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReferenceTestRequestId = table.Column<int>(type: "integer", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequests", x => x.TestRequestId);
                    table.ForeignKey(
                        name: "FK_TestRequests_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalSchema: "qlabs",
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequests_Levels_LevelId",
                        column: x => x.LevelId,
                        principalSchema: "qlabs",
                        principalTable: "Levels",
                        principalColumn: "LevelId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequests_PrintTypes_PrintTypeId",
                        column: x => x.PrintTypeId,
                        principalSchema: "qlabs",
                        principalTable: "PrintTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestRequests_SampleTypes_SampleTypeId",
                        column: x => x.SampleTypeId,
                        principalSchema: "qlabs",
                        principalTable: "SampleTypes",
                        principalColumn: "SampleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequests_TestRequests_ReferenceTestRequestId",
                        column: x => x.ReferenceTestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestRequests_TestStages_TestStageId",
                        column: x => x.TestStageId,
                        principalSchema: "qlabs",
                        principalTable: "TestStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequests_TestStandards_TestStandardId",
                        column: x => x.TestStandardId,
                        principalSchema: "qlabs",
                        principalTable: "TestStandards",
                        principalColumn: "TestStandardId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleMappings",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleMappings_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "qlabs",
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleMappings_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "qlabs",
                        principalTable: "Users",
                        principalColumn: "UsersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerReviewTestRequest",
                schema: "qlabs",
                columns: table => new
                {
                    CustomerReviewsCustomerReviewId = table.Column<int>(type: "integer", nullable: false),
                    TestRequestId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerReviewTestRequest", x => new { x.CustomerReviewsCustomerReviewId, x.TestRequestId });
                    table.ForeignKey(
                        name: "FK_CustomerReviewTestRequest_CustomerReviews_CustomerReviewsCu~",
                        column: x => x.CustomerReviewsCustomerReviewId,
                        principalSchema: "qlabs",
                        principalTable: "CustomerReviews",
                        principalColumn: "CustomerReviewId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerReviewTestRequest_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestReports",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestRequestId = table.Column<int>(type: "integer", nullable: false),
                    BarCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LabLocationId = table.Column<int>(type: "integer", nullable: true),
                    TestMethodId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CheckedBy = table.Column<int>(type: "integer", nullable: true),
                    CheckedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovedBy = table.Column<int>(type: "integer", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectedBy = table.Column<int>(type: "integer", nullable: true),
                    RejectedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Remarks = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsRevision = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    OriginalReportId = table.Column<int>(type: "integer", nullable: true),
                    RevisionSuffix = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestReports_LabLocations_LabLocationId",
                        column: x => x.LabLocationId,
                        principalSchema: "qlabs",
                        principalTable: "LabLocations",
                        principalColumn: "LabLocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReports_TestMethods_TestMethodId",
                        column: x => x.TestMethodId,
                        principalSchema: "qlabs",
                        principalTable: "TestMethods",
                        principalColumn: "TestMethodId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReports_TestReports_OriginalReportId",
                        column: x => x.OriginalReportId,
                        principalSchema: "qlabs",
                        principalTable: "TestReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReports_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestWashCareImages",
                schema: "qlabs",
                columns: table => new
                {
                    TestRequestId = table.Column<int>(type: "integer", nullable: false),
                    ImageFileName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestWashCareImages", x => new { x.TestRequestId, x.ImageFileName });
                    table.ForeignKey(
                        name: "FK_TestRequestWashCareImages_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestWashCareInstruction",
                schema: "qlabs",
                columns: table => new
                {
                    TestRequestId = table.Column<int>(type: "integer", nullable: false),
                    WashCaresWashCareInstructionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestWashCareInstruction", x => new { x.TestRequestId, x.WashCaresWashCareInstructionId });
                    table.ForeignKey(
                        name: "FK_TestRequestWashCareInstruction_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestRequestWashCareInstruction_WashCareInstructions_WashCar~",
                        column: x => x.WashCaresWashCareInstructionId,
                        principalSchema: "qlabs",
                        principalTable: "WashCareInstructions",
                        principalColumn: "WashCareInstructionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestTestRequest",
                schema: "qlabs",
                columns: table => new
                {
                    TestRequestId = table.Column<int>(type: "integer", nullable: false),
                    TestsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestTestRequest", x => new { x.TestRequestId, x.TestsId });
                    table.ForeignKey(
                        name: "FK_TestTestRequest_TestRequests_TestRequestId",
                        column: x => x.TestRequestId,
                        principalSchema: "qlabs",
                        principalTable: "TestRequests",
                        principalColumn: "TestRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestTestRequest_Tests_TestsId",
                        column: x => x.TestsId,
                        principalSchema: "qlabs",
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SampleDetails",
                schema: "qlabs",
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
                        principalSchema: "qlabs",
                        principalTable: "SampleFieldMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleDetails_TestReports_TestReportId",
                        column: x => x.TestReportId,
                        principalSchema: "qlabs",
                        principalTable: "TestReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestReportSections",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportId = table.Column<int>(type: "integer", nullable: false),
                    TestId = table.Column<int>(type: "integer", nullable: false),
                    TemplateId = table.Column<int>(type: "integer", nullable: true),
                    TestMethodId = table.Column<int>(type: "integer", nullable: true),
                    TemplateVersionUsed = table.Column<int>(type: "integer", nullable: false),
                    TestName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestReportSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestReportSections_ReportTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "qlabs",
                        principalTable: "ReportTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestReportSections_TestMethods_TestMethodId",
                        column: x => x.TestMethodId,
                        principalSchema: "qlabs",
                        principalTable: "TestMethods",
                        principalColumn: "TestMethodId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestReportSections_TestReports_TestReportId",
                        column: x => x.TestReportId,
                        principalSchema: "qlabs",
                        principalTable: "TestReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestReportSections_Tests_TestId",
                        column: x => x.TestId,
                        principalSchema: "qlabs",
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportColumns",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportSectionId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DataType = table.Column<string>(type: "text", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    FieldType = table.Column<string>(type: "text", nullable: false),
                    SourceTemplateColumnId = table.Column<int>(type: "integer", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportColumns_TemplateColumns_SourceTemplateColumnId",
                        column: x => x.SourceTemplateColumnId,
                        principalSchema: "qlabs",
                        principalTable: "TemplateColumns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReportColumns_TestReportSections_TestReportSectionId",
                        column: x => x.TestReportSectionId,
                        principalSchema: "qlabs",
                        principalTable: "TestReportSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportRows",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportSectionId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    FieldType = table.Column<string>(type: "text", nullable: false),
                    SourceTemplateRowId = table.Column<int>(type: "integer", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportRows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportRows_TemplateRows_SourceTemplateRowId",
                        column: x => x.SourceTemplateRowId,
                        principalSchema: "qlabs",
                        principalTable: "TemplateRows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReportRows_TestReportSections_TestReportSectionId",
                        column: x => x.TestReportSectionId,
                        principalSchema: "qlabs",
                        principalTable: "TestReportSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportCells",
                schema: "qlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestReportSectionId = table.Column<int>(type: "integer", nullable: false),
                    ReportRowId = table.Column<int>(type: "integer", nullable: false),
                    ReportColumnId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportCells_ReportColumns_ReportColumnId",
                        column: x => x.ReportColumnId,
                        principalSchema: "qlabs",
                        principalTable: "ReportColumns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportCells_ReportRows_ReportRowId",
                        column: x => x.ReportRowId,
                        principalSchema: "qlabs",
                        principalTable: "ReportRows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportCells_TestReportSections_TestReportSectionId",
                        column: x => x.TestReportSectionId,
                        principalSchema: "qlabs",
                        principalTable: "TestReportSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedDate",
                schema: "qlabs",
                table: "AuditLogs",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Screen_CreatedDate",
                schema: "qlabs",
                table: "AuditLogs",
                columns: new[] { "Screen", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserBioId_CreatedDate",
                schema: "qlabs",
                table: "AuditLogs",
                columns: new[] { "UserBioId", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerReviewTestRequest_TestRequestId",
                schema: "qlabs",
                table: "CustomerReviewTestRequest",
                column: "TestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturePermissionTypes_FeatureId",
                schema: "qlabs",
                table: "FeaturePermissionTypes",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturePermissionTypes_FeatureId_PermissionTypeId",
                schema: "qlabs",
                table: "FeaturePermissionTypes",
                columns: new[] { "FeatureId", "PermissionTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeaturePermissionTypes_PermissionTypeId",
                schema: "qlabs",
                table: "FeaturePermissionTypes",
                column: "PermissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Features_Code",
                schema: "qlabs",
                table: "Features",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Features_ParentFeatureId",
                schema: "qlabs",
                table: "Features",
                column: "ParentFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionTypes_Code",
                schema: "qlabs",
                table: "PermissionTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_ReportColumnId",
                schema: "qlabs",
                table: "ReportCells",
                column: "ReportColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_ReportRowId",
                schema: "qlabs",
                table: "ReportCells",
                column: "ReportRowId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCells_TestReportSectionId_ReportRowId_ReportColumnId",
                schema: "qlabs",
                table: "ReportCells",
                columns: new[] { "TestReportSectionId", "ReportRowId", "ReportColumnId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_SourceTemplateColumnId",
                schema: "qlabs",
                table: "ReportColumns",
                column: "SourceTemplateColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportColumns_TestReportSectionId",
                schema: "qlabs",
                table: "ReportColumns",
                column: "TestReportSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportRows_SourceTemplateRowId",
                schema: "qlabs",
                table: "ReportRows",
                column: "SourceTemplateRowId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportRows_TestReportSectionId",
                schema: "qlabs",
                table: "ReportRows",
                column: "TestReportSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_FeatureId",
                schema: "qlabs",
                table: "RoleFeaturePermissions",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_PermissionTypeId",
                schema: "qlabs",
                table: "RoleFeaturePermissions",
                column: "PermissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_RoleId",
                schema: "qlabs",
                table: "RoleFeaturePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleFeaturePermissions_RoleId_FeatureId_PermissionTypeId",
                schema: "qlabs",
                table: "RoleFeaturePermissions",
                columns: new[] { "RoleId", "FeatureId", "PermissionTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleMappings_RoleId",
                schema: "qlabs",
                table: "RoleMappings",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMappings_UserId",
                schema: "qlabs",
                table: "RoleMappings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleDetails_SampleFieldId",
                schema: "qlabs",
                table: "SampleDetails",
                column: "SampleFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleDetails_TestReportId_SampleFieldId",
                schema: "qlabs",
                table: "SampleDetails",
                columns: new[] { "TestReportId", "SampleFieldId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldCategoryMappings_CategoryId",
                schema: "qlabs",
                table: "SampleFieldCategoryMappings",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldCategoryMappings_SampleFieldId_CategoryId",
                schema: "qlabs",
                table: "SampleFieldCategoryMappings",
                columns: new[] { "SampleFieldId", "CategoryId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_SampleFieldMasters_FieldName",
                schema: "qlabs",
                table: "SampleFieldMasters",
                column: "FieldName",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateColumns_TemplateId",
                schema: "qlabs",
                table: "TemplateColumns",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateRows_TemplateId",
                schema: "qlabs",
                table: "TemplateRows",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestMethods_TestStandardId",
                schema: "qlabs",
                table: "TestMethods",
                column: "TestStandardId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_BarCode",
                schema: "qlabs",
                table: "TestReports",
                column: "BarCode");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_LabLocationId",
                schema: "qlabs",
                table: "TestReports",
                column: "LabLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_OriginalReportId",
                schema: "qlabs",
                table: "TestReports",
                column: "OriginalReportId",
                unique: true,
                filter: "\"OriginalReportId\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_TestMethodId",
                schema: "qlabs",
                table: "TestReports",
                column: "TestMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReports_TestRequestId",
                schema: "qlabs",
                table: "TestReports",
                column: "TestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TemplateId",
                schema: "qlabs",
                table: "TestReportSections",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestId",
                schema: "qlabs",
                table: "TestReportSections",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestMethodId",
                schema: "qlabs",
                table: "TestReportSections",
                column: "TestMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportSections_TestReportId",
                schema: "qlabs",
                table: "TestReportSections",
                column: "TestReportId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_BarCode",
                schema: "qlabs",
                table: "TestRequests",
                column: "BarCode");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_DivisionId",
                schema: "qlabs",
                table: "TestRequests",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_JobNo",
                schema: "qlabs",
                table: "TestRequests",
                column: "JobNo");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_LevelId",
                schema: "qlabs",
                table: "TestRequests",
                column: "LevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_PrintTypeId",
                schema: "qlabs",
                table: "TestRequests",
                column: "PrintTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_ReferenceTestRequestId",
                schema: "qlabs",
                table: "TestRequests",
                column: "ReferenceTestRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_SampleTypeId",
                schema: "qlabs",
                table: "TestRequests",
                column: "SampleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_TestStageId",
                schema: "qlabs",
                table: "TestRequests",
                column: "TestStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequests_TestStandardId",
                schema: "qlabs",
                table: "TestRequests",
                column: "TestStandardId");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestWashCareInstruction_WashCaresWashCareInstruction~",
                schema: "qlabs",
                table: "TestRequestWashCareInstruction",
                column: "WashCaresWashCareInstructionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tests_ReportTemplateId",
                schema: "qlabs",
                table: "Tests",
                column: "ReportTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestTestRequest_TestsId",
                schema: "qlabs",
                table: "TestTestRequest",
                column: "TestsId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserBioId",
                schema: "qlabs",
                table: "Users",
                column: "UserBioId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "ColorFastnesses",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "CustomerReviewTestRequest",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "FeaturePermissionTypes",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "ReportCells",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "RoleFeaturePermissions",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "RoleMappings",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "SampleDetails",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "SampleFieldCategoryMappings",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestRequestWashCareImages",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestRequestWashCareInstruction",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestTestRequest",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "CustomerReviews",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "ReportColumns",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "ReportRows",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Features",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "PermissionTypes",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "SampleFieldMasters",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "WashCareInstructions",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TemplateColumns",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TemplateRows",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestReportSections",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestReports",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Tests",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "LabLocations",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestMethods",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestRequests",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "ReportTemplates",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Divisions",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "Levels",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "PrintTypes",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "SampleTypes",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestStages",
                schema: "qlabs");

            migrationBuilder.DropTable(
                name: "TestStandards",
                schema: "qlabs");
        }
    }
}
