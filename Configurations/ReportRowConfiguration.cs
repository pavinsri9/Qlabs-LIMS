using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ReportRowConfiguration : BaseEntityConfiguration<ReportRow>
    {
        public override void Configure(EntityTypeBuilder<ReportRow> builder)
        {
            base.Configure(builder);

            builder.ToTable("ReportRows");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.Sequence)
                .IsRequired();

            builder.Property(r => r.FieldType)
                .IsRequired()
                .HasConversion<string>();

            builder.HasOne(r => r.Section)
                .WithMany(s => s.Rows)
                .HasForeignKey(r => r.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<TemplateRow>()
                .WithMany()
                .HasForeignKey(r => r.SourceTemplateRowId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
