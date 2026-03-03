using System;

namespace App.Core.Models.Patient.OrgClientDocuments
{
    public class OrgClientDocumentsResponseDto
    {
        public int ClientId { get; set; }
        public int ClientDocId { get; set; }
        public int? DocumentTypeId { get; set; }
        public string ProviderName { get; set; }
        public string DocumentName { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public string DocumentExtension { get; set; }
        public string? DocumentFrontImageUrl { get; set; }
        public string DocumentBase64Image { get; set; } = string.Empty;
        public int OrgMemberUserId { get; set; } //ProviderId
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string CreatedOn { get; set; }
        public int totalrecords { get; set; }
    }
}
