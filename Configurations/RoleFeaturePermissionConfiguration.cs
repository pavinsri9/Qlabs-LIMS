using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class RoleFeaturePermissionConfiguration : BaseEntityConfiguration<RoleFeaturePermission>
    {
        public override void Configure(EntityTypeBuilder<RoleFeaturePermission> builder)
        {
            base.Configure(builder);

            builder.ToTable("RoleFeaturePermissions");

            builder.HasKey(rfp => rfp.Id);

            builder.Property(rfp => rfp.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(rfp => rfp.Role)
                .WithMany()
                .HasForeignKey(rfp => rfp.RoleId)
                .HasPrincipalKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(rfp => rfp.Feature)
                .WithMany(f => f.RoleFeaturePermissions)
                .HasForeignKey(rfp => rfp.FeatureId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(rfp => rfp.PermissionType)
                .WithMany(pt => pt.RoleFeaturePermissions)
                .HasForeignKey(rfp => rfp.PermissionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Composite unique constraint: (RoleId, FeatureId, PermissionTypeId)
            builder.HasIndex(rfp => new { rfp.RoleId, rfp.FeatureId, rfp.PermissionTypeId })
                .IsUnique();

            // Indexes on foreign keys
            builder.HasIndex(rfp => rfp.RoleId);
            builder.HasIndex(rfp => rfp.FeatureId);
            builder.HasIndex(rfp => rfp.PermissionTypeId);
        }
    }
}
