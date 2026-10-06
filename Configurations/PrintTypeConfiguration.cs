using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class PrintTypeConfiguration : BaseEntityConfiguration<PrintType>
    {
        public override void Configure(EntityTypeBuilder<PrintType> builder)
        {
            base.Configure(builder);

            builder.ToTable("PrintTypes");

            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.PrintTyp)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(pt => pt.IsActive)
                .HasDefaultValue(true);
        }
    }
}
