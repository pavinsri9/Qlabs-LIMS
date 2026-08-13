using Qlabs.Configurations.Common;
using Testing_Module.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TemplateColumnConfiguration : BaseEntityConfiguration<TemplateColumn>
    {
        public override void Configure(EntityTypeBuilder<TemplateColumn> builder)
        {
            base.Configure(builder);

            builder.ToTable("TemplateColumns");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.DataType)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(c => c.Sequence)
                .IsRequired();

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(c => c.Template)
                .WithMany(t => t.Columns)
                .HasForeignKey(c => c.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
