using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TestConfiguration : BaseEntityConfiguration<Test>
    {
        public override void Configure(EntityTypeBuilder<Test> builder)
        {
            base.Configure(builder);

            builder.ToTable("Tests");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TestName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Remarks)
                .HasMaxLength(500);

            builder.Property(t => t.IsActive)
                .HasDefaultValue(true);

            builder.Property(t => t.CategoryId)
                .IsRequired(false);

            // Many Tests can share one ReportTemplate (many-to-one).
            // Deleting a ReportTemplate NULLs this FK rather than cascading.
            builder.HasOne(t => t.ReportTemplate)
                .WithMany()
                .HasForeignKey(t => t.ReportTemplateId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
