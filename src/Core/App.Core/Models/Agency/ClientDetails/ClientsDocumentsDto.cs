using System;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientsDocumentsDto
    {
        public int ClientId { get; set; }
        public int OrgMemberUserId { get; set; }
        public int ClientDocId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string DocumentName { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        //public string FileName { get; set; } = string.Empty;
        public string DocumentFrontImageUrl { get; set; } = string.Empty;
        public string DocumentExtension { get; set; } = string.Empty;
        public string DocumentBase64Image { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int totalrecords { get; set; }
    }
}
