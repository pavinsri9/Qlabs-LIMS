using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.AuditLogId);
            builder.Property(a => a.AuditLogId).ValueGeneratedOnAdd();

            builder.Property(a => a.UserBioId)
                .IsRequired();

            builder.Property(a => a.Screen)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(a => a.Action)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(a => a.CreatedDate)
                .IsRequired();

            builder.HasIndex(a => a.CreatedDate);
            builder.HasIndex(a => new { a.Screen, a.CreatedDate });
            builder.HasIndex(a => new { a.UserBioId, a.CreatedDate });
        }
    }
}
