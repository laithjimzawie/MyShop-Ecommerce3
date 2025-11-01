using System;
using System.ComponentModel.DataAnnotations;

namespace MyShop.Core.Entities
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public decimal Price { get; set; }
        public int Stock { get; set; }

        [MaxLength(255)]
        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // المنتج من الذي أنشأه؟ (Admin)
        public int CreatedByAdminId { get; set; }
        public User CreatedByAdmin { get; set; }
    }
}
