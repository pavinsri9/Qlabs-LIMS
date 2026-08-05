using Qlabs.API.Models.Entites;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class MenuRoleMapConfiguration : BaseEntityConfiguration<MenuRoleMap>
    {
        public override void Configure(EntityTypeBuilder<MenuRoleMap> builder)
        {
            base.Configure(builder);

            builder.ToTable("MenuRoleMaps");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(m => m.Menu)
                .WithMany()
                .HasForeignKey(m => m.MenuId)
                .HasPrincipalKey(m => m.MenuId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Role)
                .WithMany()
                .HasForeignKey(m => m.RoleId)
                .HasPrincipalKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // One permission row per role + menu
            builder.HasIndex(m => new { m.RoleId, m.MenuId })
                .IsUnique();
        }
    }
}
