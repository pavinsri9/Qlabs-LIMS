using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class ColorFastnessConfiguration : BaseEntityConfiguration<ColorFastness>
    {
        public override void Configure(EntityTypeBuilder<ColorFastness> builder)
        {
            base.Configure(builder);

            builder.ToTable("ColorFastnesses");

            builder.HasKey(c => c.ColorFastnessId);

            builder.Property(c => c.ColorFastnessName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);
        }
    }
}