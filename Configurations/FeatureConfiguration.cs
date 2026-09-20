using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class FeatureConfiguration : BaseEntityConfiguration<Feature>
    {
        public override void Configure(EntityTypeBuilder<Feature> builder)
        {
            base.Configure(builder);

            builder.ToTable("Features");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Code)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(f => f.Code)
                .IsUnique();

            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(f => f.IsMenu)
                .HasDefaultValue(true);

            builder.Property(f => f.IsSuperParent)
                .HasDefaultValue(false);

            builder.Property(f => f.DisplayOrder)
                .IsRequired(false);

            builder.Property(f => f.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(f => f.ParentFeatureId);

            // Self-referencing hierarchy
            builder.HasOne(f => f.ParentFeature)
                .WithMany(f => f.ChildFeatures)
                .HasForeignKey(f => f.ParentFeatureId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
