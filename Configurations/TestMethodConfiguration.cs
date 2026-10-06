using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class TestMethodConfiguration : BaseEntityConfiguration<TestMethod>
    {
        public override void Configure(EntityTypeBuilder<TestMethod> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestMethods");

            builder.HasKey(tm => tm.TestMethodId);

            builder.Property(tm => tm.TestMethodName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(tm => tm.Description)
                .HasMaxLength(500);

            builder.Property(tm => tm.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(tm => tm.TestStandard)
                .WithMany()
                .HasForeignKey(tm => tm.TestStandardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
