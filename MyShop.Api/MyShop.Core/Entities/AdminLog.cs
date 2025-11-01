using System;

namespace MyShop.Core.Entities
{
    public class AdminLog
    {
        public int LogId { get; set; }           // Primary Key
        public int AdminId { get; set; }         // من قام بالتعديل؟
        public string TargetTable { get; set; }  // على أي جدول؟
        public int? TargetId { get; set; }       // الـPK للسجل المتأثر
        public string Action { get; set; }       // Create, Update, Delete...
        public string? Description { get; set; } // تفاصيل
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;

        public User Admin { get; set; }
    }
}
