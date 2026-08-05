using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class RoleMappingConfiguration : BaseEntityConfiguration<RoleMapping>
    {
        public override void Configure(EntityTypeBuilder<RoleMapping> builder)
        {
            base.Configure(builder);

            builder.ToTable("RoleMappings");

            builder.HasKey(rm => rm.Id);

            builder.Property(rm => rm.UserId)
                .IsRequired();

            builder.Property(rm => rm.DepartmentId)
                .IsRequired();

            builder.Property(rm => rm.RoleId)
                .IsRequired();

            // Foreign key to Users
            builder.HasOne(rm => rm.user)
                .WithMany()
                .HasForeignKey(rm => rm.UserId)
                .HasPrincipalKey(u => u.UsersId)
                .OnDelete(DeleteBehavior.Restrict);

            // Foreign key to Role
            builder.HasOne(rm => rm.role)
                .WithMany()
                .HasForeignKey(rm => rm.RoleId)
                .HasPrincipalKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index on UserId for fast lookups
            builder.HasIndex(rm => rm.UserId);

            // Composite unique index to prevent duplicate assignments
            builder.HasIndex(rm => new { rm.UserId, rm.DepartmentId })
                .IsUnique();
        }
    }
}
