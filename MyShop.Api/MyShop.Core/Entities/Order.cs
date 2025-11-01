using System;
using System.Collections.Generic;

namespace MyShop.Core.Entities
{
    public class Order
    {
        public int OrderId { get; set; }     // PK
        public int UserId { get; set; }      // الشخص الذي طلب

        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        // Pending, Paid, Shipped, Delivered, Cancelled

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public string Notes { get; set; }

        public User User { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
