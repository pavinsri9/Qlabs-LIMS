using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class SampleFieldMasterConfiguration : BaseEntityConfiguration<SampleFieldMaster>
    {
        public override void Configure(EntityTypeBuilder<SampleFieldMaster> builder)
        {
            base.Configure(builder);

            builder.ToTable("SampleFieldMasters");

            builder.HasKey(sf => sf.Id);

            builder.Property(sf => sf.FieldName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(sf => sf.Type)
                .IsRequired();

            builder.Property(sf => sf.ApiFieldKey)
                .HasMaxLength(100);

            builder.Property(sf => sf.IsActive)
                .HasDefaultValue(true);

            builder.Property(sf => sf.IsEditable)
                .HasDefaultValue(true);

            builder.HasIndex(sf => sf.FieldName)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasMany(sf => sf.CategoryMappings)
                .WithOne(cm => cm.SampleField)
                .HasForeignKey(cm => cm.SampleFieldId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

