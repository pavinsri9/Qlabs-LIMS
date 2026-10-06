using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class TestStandardConfiguration : BaseEntityConfiguration<TestStandard>
    {
        public override void Configure(EntityTypeBuilder<TestStandard> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestStandards");

            builder.HasKey(ts => ts.TestStandardId);

            builder.Property(ts => ts.TestStandardName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(ts => ts.IsActive)
                .HasDefaultValue(true);
        }
    }
}
