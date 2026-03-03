using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;

namespace App.Core.Models.InternalMail
{
    public class DeletedDataModel
    {
        public int MessageId { get; set; }
        public string? FromName { get; set; }
        public string? ToName { get; set; }
        public string? Thumbnail { get; set; }
        public bool isSendMsg { get; set; } = false;
        public bool? IsStaff { get; set; }
        public string? Subject { get; set; }
        public string? Text { get; set; }
        public DateTime? MessageDate { get; set; }
        public bool? Unread { get; set; }
        public bool? IsFavourite { get; set; }
        public string? AttachedDocs { get; set; }
        public List<string>? AttachedDocument { get; set; }
        public int? ParentMessageId { get; set; }
        public int? ToUserType { get; set; }
        public int? FromUserType { get; set; }
        public int FromUserID { get; set; }
        public int ToUserID { get; set; }
        public int ClientId { get; set; }
        public bool? FromInbox { get; set; }
        public int? TotalCount { get; set; }
        public decimal? TotalRecords { get; set; }
    }
}
