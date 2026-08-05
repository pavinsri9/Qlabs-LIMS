using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class UserDepartmentConfiguration
        : BaseEntityConfiguration<UserDepartment>
    {
        public override void Configure(EntityTypeBuilder<UserDepartment> builder)
        {
            base.Configure(builder);

            builder.ToTable("UserDepartments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.DepartmentId)
                .IsRequired();

            // Foreign key: UserDepartment.UserId → Users.UsersId
            builder.HasOne(ud => ud.users)
                .WithMany(u => u.userDepartments)
                .HasForeignKey(ud => ud.UserId)
                .HasPrincipalKey(u => u.UsersId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index for fast user-based lookups
            builder.HasIndex(ud => ud.UserId);

            // Prevent duplicate department assignments for the same user
            builder.HasIndex(ud => new { ud.UserId, ud.DepartmentId })
                .IsUnique();
        }
    }
}