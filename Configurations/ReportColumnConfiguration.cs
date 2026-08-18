using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ReportColumnConfiguration : BaseEntityConfiguration<ReportColumn>
    {
        public override void Configure(EntityTypeBuilder<ReportColumn> builder)
        {
            base.Configure(builder);

            builder.ToTable("ReportColumns");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.DataType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(c => c.Sequence)
                .IsRequired();

            builder.Property(c => c.FieldType)
                .IsRequired()
                .HasConversion<string>();

            builder.HasOne(c => c.Section)
                .WithMany(s => s.Columns)
                .HasForeignKey(c => c.TestReportSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<TemplateColumn>()
                .WithMany()
                .HasForeignKey(c => c.SourceTemplateColumnId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
