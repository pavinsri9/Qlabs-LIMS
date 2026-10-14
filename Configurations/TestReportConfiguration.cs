using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TestReportConfiguration : BaseEntityConfiguration<TestReport>
    {
        public override void Configure(EntityTypeBuilder<TestReport> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestReports");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.BarCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(r => r.BarCode);

            builder.HasOne(r => r.LabLocation)
                .WithMany()
                .HasForeignKey(r => r.LabLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.TestMethod)
                .WithMany()
                .HasForeignKey(r => r.TestMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.Status)
                .IsRequired();

            builder.Property(r => r.Remarks)
                .HasMaxLength(1000);

            builder.HasOne(r => r.TestRequest)
                .WithMany()
                .HasForeignKey(r => r.TestRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.IsRevision)
                .HasDefaultValue(false);

            builder.Property(r => r.RevisionSuffix)
                .HasMaxLength(10);

            builder.HasOne(r => r.OriginalReport)
                .WithMany()
                .HasForeignKey(r => r.OriginalReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.OriginalReportId)
                .IsUnique()
                .HasFilter("\"OriginalReportId\" IS NOT NULL AND \"IsDelete\" = false");

            builder.HasMany(r => r.Sections)
                .WithOne(s => s.Report)
                .HasForeignKey(s => s.TestReportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
