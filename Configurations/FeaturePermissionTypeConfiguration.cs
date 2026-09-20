using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class FeaturePermissionTypeConfiguration : BaseEntityConfiguration<FeaturePermissionType>
    {
        public override void Configure(EntityTypeBuilder<FeaturePermissionType> builder)
        {
            base.Configure(builder);

            builder.ToTable("FeaturePermissionTypes");

            builder.HasKey(fpt => fpt.Id);

            builder.HasOne(fpt => fpt.Feature)
                .WithMany(f => f.FeaturePermissionTypes)
                .HasForeignKey(fpt => fpt.FeatureId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(fpt => fpt.PermissionType)
                .WithMany(pt => pt.FeaturePermissionTypes)
                .HasForeignKey(fpt => fpt.PermissionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Each feature can link to a given permission type only once
            builder.HasIndex(fpt => new { fpt.FeatureId, fpt.PermissionTypeId })
                .IsUnique();

            builder.HasIndex(fpt => fpt.FeatureId);
            builder.HasIndex(fpt => fpt.PermissionTypeId);
        }
    }
}
