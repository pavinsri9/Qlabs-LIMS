using Qlabs.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations.Common
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
        where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(e => e.IsDelete)
                .HasDefaultValue(false);

            builder.Property(e => e.CreatedBy);

            builder.Property(e => e.CreatedDate)
                .IsRequired();

            builder.Property(e => e.UpdatedBy);

            builder.Property(e => e.UpdateDate);

            // Global query filter to exclude soft-deleted records
            builder.HasQueryFilter(e => !e.IsDelete);
        }
    }
}
