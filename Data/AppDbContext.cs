using Microsoft.EntityFrameworkCore;
using Qlabs.API.Models.Entites;
using Qlabs.Models.Entity;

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
        public DbSet<UnitMaster> UnitMasters { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<WashCareInstruction> WashCareInstructions { get; set; }
        public DbSet<TestStandard> TestStandards { get; set; }
        public DbSet<TestRequest> TestRequests { get; set; }

        
        // --- Menu permission feature ---
        public DbSet<Menu> Menus { get; set; }
        public DbSet<MenuRoleMap> MenuRoleMaps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Automatically applies all IEntityTypeConfiguration<T> implementations
            // found in this assembly (RoleConfiguration, UserConfiguration, MenuConfiguration, etc.)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
