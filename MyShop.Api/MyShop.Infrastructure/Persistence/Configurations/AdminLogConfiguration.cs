using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyShop.Core.Entities;

namespace MyShop.Infrastructure.Persistence.Configurations
{
    public class AdminLogConfiguration : IEntityTypeConfiguration<AdminLog>
    {
        public void Configure(EntityTypeBuilder<AdminLog> builder)
        {
            builder.ToTable("AdminLogs", "admin");

            builder.HasKey(l => l.LogId);

            builder.Property(l => l.TargetTable)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(l => l.Action)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(l => l.Description)
                   .HasMaxLength(255);

            builder.HasOne(l => l.Admin)
                   .WithMany()
                   .HasForeignKey(l => l.AdminId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
