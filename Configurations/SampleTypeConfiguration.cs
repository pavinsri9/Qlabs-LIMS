using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class SampleTypeConfiguration : BaseEntityConfiguration<SampleType>
    {
        public override void Configure(EntityTypeBuilder<SampleType> builder)
        {
            base.Configure(builder);

            builder.ToTable("SampleTypes");

            builder.HasKey(st => st.SampleId);

            builder.Property(st => st.SampleName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(st => st.IsActive)
                .HasDefaultValue(true);
        }
    }
}
