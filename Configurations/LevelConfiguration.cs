using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs_Api_main.Models.Entity;

namespace Qlabs.Configurations
{
    public class LevelConfiguration : BaseEntityConfiguration<Level>
    {
        public override void Configure(EntityTypeBuilder<Level> builder)
        {
            base.Configure(builder);

            builder.ToTable("Levels");

            builder.HasKey(l => l.LevelId);

            builder.Property(l => l.LevelName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(l => l.IsActive)
                .HasDefaultValue(true);
        }
    }
}
