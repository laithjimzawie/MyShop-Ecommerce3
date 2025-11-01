using System;

namespace MyShop.Core.Entities
{
    public class Message
    {
        public int MessageId { get; set; }      // Primary Key
        public int FromUserId { get; set; }     // المرسل
        public int ToUserId { get; set; }       // المستقبل

        public string? Title { get; set; }
        public string Body { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReadAt { get; set; }    // وقت قراءة الرسالة

        public User FromUser { get; set; }
        public User ToUser { get; set; }
    }
}
