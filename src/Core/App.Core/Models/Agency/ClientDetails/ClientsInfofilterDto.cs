using System;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientsInfofilterDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchText { get; set; }
        public int? OrganisationId { get; set; }
        public int? ProviderId { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; } = "ASC";
        public RequestFilterClientInfo RequestFilterClientInfo { get; set; }
    }

    public class RequestFilterClientInfo
    {
        public int? Clinician { get; set; }
        public string InsuranceProvider { get; set; }
        public string Status { get; set; }
        public string Phone { get; set; }
        public DateTime? start { get; set; } = null;
    }

    public class ClientRequestActiveDto
    {
        public int ClientId { get; set; }
        public bool IsActive { get; set; } = false;
    }
    public class ClientPortalAccessDto
    {
        public int ClientId { get; set; }
        public bool HasPortalAccess { get; set; }

    }
    public class CheckMRNRequestDto
    {
        public int OrganizationId { get; set; }
        public string MRN { get; set; } = string.Empty;
    }
    public class ClientRequestLockDto
    {
        public int ClientId { get; set; }
        public bool IsLock { get; set; } = false;
    }
}
