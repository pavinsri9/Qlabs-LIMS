using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TemplateRowConfiguration : BaseEntityConfiguration<TemplateRow>
    {
        public override void Configure(EntityTypeBuilder<TemplateRow> builder)
        {
            base.Configure(builder);

            builder.ToTable("TemplateRows");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.Sequence)
                .IsRequired();

            builder.Property(r => r.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(r => r.Template)
                .WithMany(t => t.Rows)
                .HasForeignKey(r => r.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
