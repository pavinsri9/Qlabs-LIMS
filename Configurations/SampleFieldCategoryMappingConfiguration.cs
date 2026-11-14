using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class SampleFieldCategoryMappingConfiguration : BaseEntityConfiguration<SampleFieldCategoryMapping>
    {
        public override void Configure(EntityTypeBuilder<SampleFieldCategoryMapping> builder)
        {
            base.Configure(builder);

            builder.ToTable("SampleFieldCategoryMappings");

            builder.HasKey(cm => cm.Id);

            builder.HasOne(cm => cm.SampleField)
                .WithMany(sf => sf.CategoryMappings)
                .HasForeignKey(cm => cm.SampleFieldId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cm => cm.Category)
                .WithMany()
                .HasForeignKey(cm => cm.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(cm => new { cm.SampleFieldId, cm.CategoryId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");
        }
    }
}

