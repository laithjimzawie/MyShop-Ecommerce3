using System;

namespace MyShop.Core.Entities
{
    public class AdminUserAction
    {
        public int ActionId { get; set; }        // Primary Key
        public int AdminId { get; set; }         // الإدمن الذي قام بالإجراء
        public int TargetUserId { get; set; }    // المستخدم الذي تم تطبيق الإجراء عليه

        public string ActionType { get; set; } = "Ban";  // Ban, Unban, Warn, Suspend
        public string? Reason { get; set; }              // سبب الإجراء
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }         // تاريخ انتهاء الحظر (لو مؤقت)
        public bool IsActive { get; set; } = true;

        public User Admin { get; set; }
        public User TargetUser { get; set; }
    }
}
