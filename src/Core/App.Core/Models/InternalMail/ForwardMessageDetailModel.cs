using System;

namespace App.Core.Models.InternalMail
{
    public class ForwardMessageDetailModel
    {
        public int MessageId { get; set; }
        public DateTime MessageDate { get; set; }
        public string ToName { get; set; }
        public string FromName { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }
        public string ForwardReply { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public int? ParentMessageId { get; set; }
        public int FromUserType { get; set; }
        public int ToUserType { get; set; }
    }
}
