using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class AdminUserActionConfiguration : IEntityTypeConfiguration<AdminUserAction>
    {
        public void Configure(EntityTypeBuilder<AdminUserAction> builder)
        {
            builder.ToTable("AdminUserActions", "auth");

            builder.HasKey(a => a.ActionId);

            // نوع الإجراء: Ban, Warn, Suspend, Unban...
            builder.Property(a => a.ActionType)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(a => a.Reason)
                   .HasMaxLength(500);

            // الربط مع الأدمن الذي اتخذ الإجراء
            builder.HasOne(a => a.Admin)
                   .WithMany()
                   .HasForeignKey(a => a.AdminId)
                   .OnDelete(DeleteBehavior.Restrict);

            // الربط مع المستخدم الذي تم تطبيق الإجراء عليه
            builder.HasOne(a => a.TargetUser)
                   .WithMany()
                   .HasForeignKey(a => a.TargetUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
