using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qlabs.Models.Entity;

namespace Qlabs.Configurations
{
    public class LoginHistoryConfiguration : IEntityTypeConfiguration<LoginHistory>
    {
        public void Configure(EntityTypeBuilder<LoginHistory> builder)
        {
            builder.ToTable("LoginHistories");

            builder.HasKey(l => l.LoginHistoryId);
            builder.Property(l => l.LoginHistoryId).ValueGeneratedOnAdd();

            builder.Property(l => l.UsersId)
                .IsRequired();

            builder.Property(l => l.UserBioId)
                .IsRequired();

            builder.Property(l => l.UserName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(l => l.LoginDateTime)
                .IsRequired();

            builder.Property(l => l.LogoutDateTime);

            builder.Property(l => l.LogoutType)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(l => l.SystemIP)
                .IsRequired()
                .HasMaxLength(100)
                .HasDefaultValue(string.Empty);

            builder.HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UsersId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(l => l.UsersId);
            builder.HasIndex(l => l.UserBioId);
            builder.HasIndex(l => l.LoginDateTime);
            builder.HasIndex(l => l.LogoutDateTime);
        }
    }
}
