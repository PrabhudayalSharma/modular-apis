using System;

namespace App.Core.Models.Claims
{
    public class GetClaimsForLedgerRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;
        public string StatusId { get; set; } = null;
        public int? PatientId { get; set; } = null;
    }

    public class GetClaimsForLedgerDto
    {
        public int ClaimId { get; set; }
        public int AppointmentId { get; set; }
        public decimal InsurancePaid { get; set; }
        public int SubmittedClaimId { get; set; }
        public decimal PatientResponsibility { get; set; }
        public decimal TotalAdjustments { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }
        public decimal TotalCharge { get; set; }
        public DateTime DOS { get; set; }
        public int PaymentId { get; set; }
        public string ClaimStatus { get; set; }
        public decimal PatientPaid { get; set; }
        public decimal AddOnPaid { get; set; }
        public decimal PatientBalance { get; set; }
        public decimal PatientAdjustments { get; set; }
        public decimal InsuranceBalance { get; set; }
        public decimal InsuranceAdjustments { get; set; }
        public string CPT { get; set; }
        public int TotalRecords { get; set; }
        public decimal TotalInsuranceBalance { get; set; }
        public decimal TotalPatientBalance { get; set; }
        public bool? SelfPay { get; set; }
        public string SubmittedStatus { get; set; }
    }
}
