using Microsoft.EntityFrameworkCore;
using Qlabs.API.Models.Entites;
using Qlabs.Models.Entity;
using Qlabs_Api_main.Models.Entity;
using Testing_Module.Models.Entity;

namespace Qlabs.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Role> Roles { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<RoleMapping> RoleMappings { get; set; }
        public DbSet<CustomerReview> CustomerReviews { get; set; }
        public DbSet<SampleType> SampleTypes { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<WashCareInstruction> WashCareInstructions { get; set; }
        public DbSet<TestRequestWashCareImage> TestRequestWashCareImages { get; set; }
        public DbSet<TestStandard> TestStandards { get; set; }
        public DbSet<TestRequest> TestRequests { get; set; }
        public DbSet<ColorFastness> ColorFastnesses { get; set; }
        public DbSet<Level> Levels {get; set; }
        public DbSet<LabLocation> LabLocations { get; set; }
        public DbSet<TestMethod> TestMethods { get; set; }
        public DbSet<TestStage> TestStages { get; set; }
        public DbSet<PrintType> PrintTypes { get; set; }
        public DbSet<ColorClassification> ColorClassifications { get; set; }
        public DbSet<Division> Divisions { get; set; }
        // --- RBAC: Policy-Based Permission System ---
        public DbSet<Feature> Features { get; set; }
        public DbSet<PermissionType> PermissionTypes { get; set; }
        public DbSet<RoleFeaturePermission> RoleFeaturePermissions { get; set; }
        public DbSet<FeaturePermissionType> FeaturePermissionTypes { get; set; }

        // --- Dynamic Test Report & Template Entities ---
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<TemplateColumn> TemplateColumns { get; set; }
        public DbSet<TemplateRow> TemplateRows { get; set; }
        public DbSet<TestReport> TestReports { get; set; }
        public DbSet<TestReportSection> TestReportSections { get; set; }
        public DbSet<ReportColumn> ReportColumns { get; set; }
        public DbSet<ReportRow> ReportRows { get; set; }
        public DbSet<ReportCell> ReportCells { get; set; }

        // --- Dynamic Sample Details & Field Master ---
        public DbSet<SampleFieldMaster> SampleFieldMasters { get; set; }
        public DbSet<SampleFieldCategoryMapping> SampleFieldCategoryMappings { get; set; }
        public DbSet<SampleDetails> SampleDetails { get; set; }

        // --- Audit Log Module ---
        public DbSet<AuditLog> AuditLogs { get; set; }

        // --- Login History Module ---
        public DbSet<LoginHistory> LoginHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("qlabs");

            // Automatically applies all IEntityTypeConfiguration<T> implementations
            // found in this assembly (RoleConfiguration, UserConfiguration, MenuConfiguration, etc.)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}