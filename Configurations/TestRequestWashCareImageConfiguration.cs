using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class TestRequestWashCareImageConfiguration : BaseEntityConfiguration<TestRequestWashCareImage>
    {
        public override void Configure(EntityTypeBuilder<TestRequestWashCareImage> builder)
        {
            base.Configure(builder);

            builder.ToTable("TestRequestWashCareImages");

            builder.HasKey(x => new { x.TestRequestId, x.ImageFileName });

            builder.Property(x => x.ImageFileName)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(x => x.TestRequest)
                .WithMany(tr => tr.WashCareImages)
                .HasForeignKey(x => x.TestRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
