using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments", "interaction");

            builder.HasKey(c => c.CommentId);

            // التعليق نفسه
            builder.Property(c => c.Message)
                   .IsRequired()
                   .HasMaxLength(500);

            // التقييم (1 إلى 5 أو null إذا ما قيّم)
            builder.Property(c => c.Rating);

            // الحالة (Visible, Hidden, Deleted)
            builder.Property(c => c.Status)
                   .HasMaxLength(20)
                   .HasDefaultValue("Visible");

            // الربط مع المستخدم
            builder.HasOne(c => c.User)
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // الربط مع المنتج
            builder.HasOne(c => c.Product)
                   .WithMany()
                   .HasForeignKey(c => c.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
