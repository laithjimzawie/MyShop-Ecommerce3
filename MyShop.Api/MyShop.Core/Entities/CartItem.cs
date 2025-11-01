using System;

namespace MyShop.Core.Entities
{
    public class CartItem
    {
        public int CartItemId { get; set; }   // PK

        public int UserId { get; set; }       // FK → User
        public int ProductId { get; set; }    // FK → Product

        public int Quantity { get; set; } = 1;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; }
        public Product Product { get; set; }
    }
}
