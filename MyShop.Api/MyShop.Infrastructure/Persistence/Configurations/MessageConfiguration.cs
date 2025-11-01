using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages", "interaction");

            builder.HasKey(m => m.MessageId);

            // العنوان اختياري
            builder.Property(m => m.Title)
                   .HasMaxLength(150);

            // الرسالة إلزامية
            builder.Property(m => m.Body)
                   .IsRequired();

            // IsRead افتراضي = false
            builder.Property(m => m.IsRead)
                   .HasDefaultValue(false);

            // الربط مع المرسل (FromUser)
            builder.HasOne(m => m.FromUser)
                   .WithMany()
                   .HasForeignKey(m => m.FromUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // الربط مع المستقبل (ToUser)
            builder.HasOne(m => m.ToUser)
                   .WithMany()
                   .HasForeignKey(m => m.ToUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
