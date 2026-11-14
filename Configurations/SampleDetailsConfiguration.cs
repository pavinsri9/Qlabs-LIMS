using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class SampleDetailsConfiguration : BaseEntityConfiguration<SampleDetails>
    {
        public override void Configure(EntityTypeBuilder<SampleDetails> builder)
        {
            base.Configure(builder);

            builder.ToTable("SampleDetails");

            builder.HasKey(sd => sd.Id);

            builder.Property(sd => sd.Value)
                .HasMaxLength(2000);

            builder.Property(sd => sd.DisplayOrder)
                .HasDefaultValue(0);

            builder.HasOne(sd => sd.TestReport)
                .WithMany(r => r.SampleDetails)
                .HasForeignKey(sd => sd.TestReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sd => sd.SampleField)
                .WithMany()
                .HasForeignKey(sd => sd.SampleFieldId)
                .OnDelete(DeleteBehavior.Restrict);

            // Composite unique constraint: TestReportId and SampleFieldId cannot duplicate within same active report
            builder.HasIndex(sd => new { sd.TestReportId, sd.SampleFieldId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");
        }
    }
}

