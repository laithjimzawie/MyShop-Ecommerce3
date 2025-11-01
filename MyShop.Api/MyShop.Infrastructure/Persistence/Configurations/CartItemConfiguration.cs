using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems", "store");

            // المفتاح الأساسي
            builder.HasKey(c => c.CartItemId);

            // يمنع تكرار نفس المنتج لنفس المستخدم
            builder.HasIndex(c => new { c.UserId, c.ProductId }).IsUnique();

            // الكمية يجب أن تكون 1 أو أكثر
            builder.Property(c => c.Quantity)
                   .IsRequired()
                   .HasDefaultValue(1);

            // العلاقات
            builder.HasOne(c => c.User)
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Product)
                   .WithMany()
                   .HasForeignKey(c => c.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
