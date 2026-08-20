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

            builder.Property(r => r.TestReportNo)
                .HasMaxLength(100);

            builder.Property(r => r.LabLocation)
                .IsRequired();

            builder.Property(r => r.Status)
                .IsRequired();

            builder.Property(r => r.Remarks)
                .HasMaxLength(1000);

            builder.HasOne(r => r.TestRequest)
                .WithMany()
                .HasForeignKey(r => r.TestRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.Sections)
                .WithOne(s => s.Report)
                .HasForeignKey(s => s.TestReportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
