using System.Collections.Generic;

namespace App.Core.Models.InternalMail
{
    public class MessageRequest
    {
        public int Id { get; set; }
        public int FromUserId { get; set; }
        public int FromUserType { get; set; }
        public List<ToUsers?> ToUserIds { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }
        public bool IsFavourite { get; set; }
        public Dictionary<string, string> Base64 { get; set; }
        public bool ForStaff { get; set; }
        public int? ParentMessageId { get; set; }
    }
    public class ToUsers
    {
        public int ToUserId { get; set; }
        public int ToUserType { get; set; }
    }
    public class FromUser
    {
        public int UserType { get; set; }
        public string? FirstName { get; set; } = "";
        public string? LastName { get; set; } = "";
        public string? Email { get; set; } = "";
    }
}
