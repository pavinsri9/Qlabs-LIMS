using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class WashCareInstructionConfiguration : BaseEntityConfiguration<WashCareInstruction>
    {
        public override void Configure(EntityTypeBuilder<WashCareInstruction> builder)
        {
            base.Configure(builder);

            builder.ToTable("WashCareInstructions");

            builder.HasKey(w => w.WashCareInstructionId);

            builder.Property(w => w.WashCareInstructionName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(w => w.GroupId)
                .IsRequired();

            builder.Property(w => w.IsActive)
                .HasDefaultValue(true);
        }
    }
}
