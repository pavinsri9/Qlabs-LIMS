using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class CustomerReviewConfiguration : BaseEntityConfiguration<CustomerReview>
    {
        public override void Configure(EntityTypeBuilder<CustomerReview> builder)
        {
            base.Configure(builder);

            builder.ToTable("CustomerReviews");

            builder.HasKey(cr => cr.CustomerReviewId);

            builder.Property(cr => cr.Review)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(cr => cr.status)
                .HasDefaultValue(true);

            builder.Property(cr => cr.DepartmentId)
                .IsRequired();

            builder.HasIndex(cr => cr.DepartmentId);
        }
    }
}
