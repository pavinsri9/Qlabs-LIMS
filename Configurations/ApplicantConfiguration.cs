using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class ApplicantConfiguration : BaseEntityConfiguration<Applicant>
    {
        public override void Configure(EntityTypeBuilder<Applicant> builder)
        {
            base.Configure(builder);

            builder.ToTable("Applicants");

            builder.HasKey(a => a.ApplicantId);

            builder.Property(a => a.ApplicantName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(a => a.IsActive)
                .HasDefaultValue(true);
        }
    }
}
