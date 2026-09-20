using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class PermissionTypeConfiguration : BaseEntityConfiguration<PermissionType>
    {
        public override void Configure(EntityTypeBuilder<PermissionType> builder)
        {
            base.Configure(builder);

            builder.ToTable("PermissionTypes");

            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(pt => pt.Code)
                .IsUnique();

            builder.Property(pt => pt.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(pt => pt.IsActive)
                .HasDefaultValue(true);
        }
    }
}
