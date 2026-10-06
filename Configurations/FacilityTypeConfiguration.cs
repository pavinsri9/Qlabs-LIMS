using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class FacilityTypeConfiguration : BaseEntityConfiguration<FacilityType>
    {
        public override void Configure(EntityTypeBuilder<FacilityType> builder)
        {
            base.Configure(builder);

            builder.ToTable("FacilityTypes");

            builder.HasKey(f => f.FacilityTypeId);

            builder.Property(f => f.Facility)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(f => f.BioId)
                .IsRequired();

            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(f => f.ContactPerson)
                .HasMaxLength(200);

            builder.Property(f => f.Email)
                .HasMaxLength(200);

            builder.Property(f => f.PhoneNumber)
                .HasMaxLength(50);

            builder.Property(f => f.IsActive)
                .HasDefaultValue(true);
        }
    }
}
