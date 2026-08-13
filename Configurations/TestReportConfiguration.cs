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

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.Status)
                .IsRequired()
                .HasConversion<string>();

            builder.HasOne(r => r.Template)
                .WithMany()
                .HasForeignKey(r => r.TemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(r => r.Columns)
                .WithOne(c => c.Report)
                .HasForeignKey(c => c.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Rows)
                .WithOne(row => row.Report)
                .HasForeignKey(row => row.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Cells)
                .WithOne()
                .HasForeignKey(cell => cell.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
