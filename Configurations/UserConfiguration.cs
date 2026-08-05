using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class UserConfiguration : BaseEntityConfiguration<Users>
    {
        public override void Configure(EntityTypeBuilder<Users> builder)
        {
            base.Configure(builder);
            
            builder.ToTable("Users");

            builder.HasKey(u => u.UsersId);

            builder.Property(u => u.UserBioId);

            builder.HasIndex(u => u.UserBioId)
                    .IsUnique();
                    
            builder.Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.UserPassword)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.Status)
                .HasDefaultValue(true);
        }
    }
}