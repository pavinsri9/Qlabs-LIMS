using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ReportTemplateConfiguration : BaseEntityConfiguration<ReportTemplate>
    {
        public override void Configure(EntityTypeBuilder<ReportTemplate> builder)
        {
            base.Configure(builder);

            builder.ToTable("ReportTemplates");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Description)
                .HasMaxLength(500);

            builder.Property(t => t.Version)
                .HasDefaultValue(1);

            builder.Property(t => t.IsActive)
                .HasDefaultValue(true);

            builder.HasMany(t => t.Columns)
                .WithOne(c => c.Template)
                .HasForeignKey(c => c.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(t => t.Rows)
                .WithOne(r => r.Template)
                .HasForeignKey(r => r.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
