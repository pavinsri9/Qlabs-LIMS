using Qlabs.Configurations.Common;
using Qlabs.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qlabs.Configurations
{
    public class MenuConfiguration : BaseEntityConfiguration<Menu>
    {
        public override void Configure(EntityTypeBuilder<Menu> builder)
        {
            base.Configure(builder);

            builder.ToTable("Menus");

            builder.HasKey(m => m.MenuId);

            builder.Property(m => m.MenuName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.ControllerName)
                .HasMaxLength(200);

            builder.Property(m => m.IsActive)
                .HasDefaultValue(true);

            builder.Property(m => m.DisplayOrder)
                .HasDefaultValue(0);

            // Self-referencing hierarchy: parent menu -> child menus.
            // (Only the User module populates children today; everything else is flat.)
            // builder.HasOne(m => m.Parent)
            //     .WithMany(m => m.Children)
            //     .HasForeignKey(m => m.ParentId)
            //     .HasPrincipalKey(m => m.MenuId)
            //     .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(m => m.ParentId);
        }
    }
}
