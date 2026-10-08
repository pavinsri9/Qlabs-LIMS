using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class DivisionConfiguration : BaseEntityConfiguration<Division>
    {
        public override void Configure(EntityTypeBuilder<Division> builder)
        {
            base.Configure(builder);

            builder.ToTable("Divisions");

            builder.HasKey(d => d.DivisionId);

            builder.Property(d => d.Category)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(d => d.BioId)
                .IsRequired();

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(d => d.ContactPerson)
                .HasMaxLength(200);

            builder.Property(d => d.Email)
                .HasMaxLength(200);

            builder.Property(d => d.PhoneNumber)
                .HasMaxLength(50);

            builder.Property(d => d.IsActive)
                .HasDefaultValue(true);
        }
    }
}
