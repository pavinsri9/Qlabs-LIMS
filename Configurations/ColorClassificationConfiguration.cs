using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ColorClassificationConfiguration : BaseEntityConfiguration<ColorClassification>
    {
        public override void Configure(EntityTypeBuilder<ColorClassification> builder)
        {
            base.Configure(builder);

            builder.ToTable("ColorClassifications");

            builder.HasKey(cc => cc.Id);

            builder.Property(cc => cc.ClassificationName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(cc => cc.IsActive)
                .HasDefaultValue(true);
        }
    }
}
