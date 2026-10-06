using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class LabLocationConfiguration : BaseEntityConfiguration<LabLocation>
    {
        public override void Configure(EntityTypeBuilder<LabLocation> builder)
        {
            base.Configure(builder);

            builder.ToTable("LabLocations");

            builder.HasKey(x => x.LabLocationId);

            builder.Property(x => x.LabName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.ShortCode)
                .HasMaxLength(400);

            builder.Property(x => x.ConcernId)
                .IsRequired();

            builder.Property(x => x.ConcernAddressId)
                .IsRequired();

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Phone)
                .HasMaxLength(50);

            builder.Property(x => x.Mobile)
                .HasMaxLength(50);

            builder.Property(x => x.Fax)
                .HasMaxLength(50);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);
        }
    }
}
