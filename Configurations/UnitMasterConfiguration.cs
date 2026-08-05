using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class UnitMasterConfiguration : BaseEntityConfiguration<UnitMaster>
    {
        public override void Configure(EntityTypeBuilder<UnitMaster> builder)
        {
            base.Configure(builder);

            builder.ToTable("UnitMasters");

            builder.HasKey(um => um.PId);

            builder.Property(um => um.UnitName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(um => um.Symbol)
                .IsRequired()
                .HasMaxLength(20);

            // Unit names should be unique
            builder.HasIndex(um => um.UnitName)
                .IsUnique();
        }
    }
}
