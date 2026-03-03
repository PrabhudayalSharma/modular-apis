using System;
using System.Collections.Generic;

namespace App.Core.Models.InternalMail
{
    public class MessageDetailModel
    {
        public int MessageId { get; set; }
        public DateTime MessageDate { get; set; }
        public string FromName { get; set; }
        public string ToName { get; set; }
        public string Thumbnail { get; set; }
        public bool IsStaff { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }
        public string AttachedDocs { get; set; }
        public List<string> AttachedDocument { get; set; }
        public int FromUserId { get; set; }
        public int FromUserType { get; set; }
        public int ToUserId { get; set; }
        public int ToUserType { get; set; }
        public int ClientID {  get; set; }
        public int? ParentMessageId { get; set; } // On reply u will get parent id
        public bool IsFavourite { get; set; }
    }
}
