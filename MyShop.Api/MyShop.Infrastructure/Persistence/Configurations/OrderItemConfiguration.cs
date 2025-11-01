using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems", "store");

            // المفتاح الأساسي
            builder.HasKey(oi => oi.OrderItemId);

            // منع تكرار نفس المنتج داخل نفس الطلب
            builder.HasIndex(oi => new { oi.OrderId, oi.ProductId }).IsUnique();

            // السعر وقت الشراء
            builder.Property(oi => oi.PriceAtPurchase)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            // الكمية تكون 1 أو أكثر
            builder.Property(oi => oi.Quantity)
                   .IsRequired()
                   .HasDefaultValue(1);

            // علاقة مع Order (للطلب)
            builder.HasOne(oi => oi.Order)
                   .WithMany(o => o.Items)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            // علاقة مع Product (للمُنتج)
            builder.HasOne(oi => oi.Product)
                   .WithMany()
                   .HasForeignKey(oi => oi.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
