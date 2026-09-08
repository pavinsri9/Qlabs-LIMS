using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TestReportSectionConfiguration : BaseEntityConfiguration<TestReportSection>
    {
        public override void Configure(EntityTypeBuilder<TestReportSection> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestReportSections");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.TestName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.Description)
                .HasMaxLength(1000);

            builder.Property(s => s.Remarks)
                .HasMaxLength(2000);

            builder.Property(s => s.DisplayOrder)
                .IsRequired();

            builder.HasOne(s => s.Report)
                .WithMany(r => r.Sections)
                .HasForeignKey(s => s.TestReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Test)
                .WithMany()
                .HasForeignKey(s => s.TestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Template)
                .WithMany()
                .HasForeignKey(s => s.TemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(s => s.TestMethod)
                .WithMany()
                .HasForeignKey(s => s.TestMethodId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(s => s.Columns)
                .WithOne(c => c.Section)
                .HasForeignKey(c => c.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Rows)
                .WithOne(row => row.Section)
                .HasForeignKey(row => row.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Cells)
                .WithOne(cell => cell.Section)
                .HasForeignKey(cell => cell.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
