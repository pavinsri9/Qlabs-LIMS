using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ReportCellConfiguration : BaseEntityConfiguration<ReportCell>
    {
        public override void Configure(EntityTypeBuilder<ReportCell> builder)
        {
            base.Configure(builder);

            builder.ToTable("ReportCells");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Value)
                .HasColumnType("text");

            builder.HasOne(c => c.Section)
                .WithMany(s => s.Cells)
                .HasForeignKey(c => c.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Row)
                .WithMany()
                .HasForeignKey(c => c.ReportRowId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Column)
                .WithMany()
                .HasForeignKey(c => c.ReportColumnId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => new { c.TestReportSectionId, c.ReportRowId, c.ReportColumnId })
                .IsUnique();
        }
    }
}
