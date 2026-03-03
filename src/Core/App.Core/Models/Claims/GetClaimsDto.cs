using System;

namespace App.Core.Models.Claims
{
    public class GetClaimsDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }
        public int? OrganisationId { get; set; }
        public int? ProviderId { get; set; }
        public string? SortField { get; set; }
        public string? SortDirection { get; set; }
        public int? hasSubmit { get; set; }
        public RequestFilterClaimsInfo? RequestFilterClientInfo { get; set; }

    }
    public class RequestFilterClaimsInfo
    {
        public int? Clinician { get; set; }
        public int? InsuranceProvider { get; set; }
        public int? Client { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
    }
}
