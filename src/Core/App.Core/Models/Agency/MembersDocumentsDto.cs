using System;

namespace App.Core.Models.Agency
{
    public class MembersDocumentsDto
    {
        public int OrgMemberUserId { get; set; }
        public int? DocumentTypeId { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public string DocumentFrontImageUrl { get; set; } = string.Empty;
    }

    public class MembersDocumentsResponse
    {
        public int OrgMemberUserId { get; set; }
        public int OrgMemberDocId { get; set; }
        public string? DocumentTypeId { get; set; }
        public int? DocumentTypeName { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public string? DocumentFrontImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
