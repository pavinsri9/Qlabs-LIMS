using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class TestStageConfiguration : BaseEntityConfiguration<TestStage>
    {
        public override void Configure(EntityTypeBuilder<TestStage> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestStages");

            builder.HasKey(ts => ts.Id);

            builder.Property(ts => ts.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(ts => ts.IsActive)
                .HasDefaultValue(true);
        }
    }
}
