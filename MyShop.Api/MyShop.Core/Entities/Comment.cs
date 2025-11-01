using System;

namespace MyShop.Core.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }

        public string Message { get; set; }
        public int? Rating { get; set; }     // 1..5 تقييم اختياري
        public string Status { get; set; } = "Visible"; // Visible, Hidden, Deleted

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; }
        public Product Product { get; set; }
    }
}
