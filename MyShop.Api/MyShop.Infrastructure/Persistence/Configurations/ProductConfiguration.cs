using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // حفظ الجدول في سكيمة store
            builder.ToTable("Products", "store");

            // المفتاح الأساسي
            builder.HasKey(p => p.ProductId);

            // اسم المنتج إلزامي وبحد أقصى 150 حرف
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            // الوصف اختياري وبحد أقصى 500 حرف
            builder.Property(p => p.Description)
                   .HasMaxLength(500);

            // السعر نوع decimal(10,2) وحده الأدنى ≥ 0
            builder.Property(p => p.Price)
                   .HasColumnType("decimal(10,2)");

            // Stock (المخزون) يجب أن لا يكون سالب
            builder.Property(p => p.Stock)
                   .IsRequired();

            // صورة المنتج
            builder.Property(p => p.ImageUrl)
                   .HasMaxLength(255);

            // العلاقة مع User (الـ Admin الذي أنشأ المنتج)
            builder.HasOne(p => p.CreatedByAdmin)
                   .WithMany()
                   .HasForeignKey(p => p.CreatedByAdminId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
