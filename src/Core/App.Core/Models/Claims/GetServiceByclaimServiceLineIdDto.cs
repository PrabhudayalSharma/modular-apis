using System;

namespace App.Core.Models.Claims
{
    public class GetServiceByclaimServiceLineIdDto
    {
        public int ClaimServiceLineId { get; set; }
        public string ServiceCode { get; set; }
        public decimal Charge { get; set; }
        public int ERAChargeId { get; set; }
        public int Unit { get; set; }
        public decimal Paid { get; set; }
        public decimal TotalAdjustments { get; set; }
        public decimal PatientResponsibility { get; set; }
        public decimal PatientPaid { get; set; }
        public decimal? PatientBalance { get; set; }
        public decimal? InsuranceBalance { get; set; }
        public decimal? TotalBalance { get; set; }
        public string PaymentType { get; set; }
        public string CheckNumber { get; set; }
        public string InsuranceCompany { get; set; }
        public DateTime DOS { get; set; }
        public DateTime PaidDate { get; set; }
        public string POS { get; set; }
        public string ProviderName { get; set; }
        public string Notes { get; set; }
        public string AssociatedEntity { get; set; }
        public decimal? Allowed { get; set; }
        public string? EDIReferenceNumber { get; set; }
        public string ReasonCodes { get; set; }
        public int InsuranceTypeId { get; set; }
    }

    public class GetServiceByclaimServiceLineIdReq
    {
        public int ClaimId { get; set; }
        public int claimServiceLineId { get; set; }

    }
}
