using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class GetClaimsVm
    {
        public int TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public List<ClaimResponseVm> ClaimResponses { get; set; }
    }

    public class ClaimResponseVm
    {
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public string ClaimStatus { get; set; }
        public string AdditionalClaimInfo { get; set; }
        public int SubmissionType { get; set; }
        public DateTime SubmittedDate { get; set; }
        public int ClaimPaymentStatus { get; set; }
        public DateTime ClaimSettledDate { get; set; }
        public string InsuranceCompanyName { get; set; }
        public string Pat_Name_f { get; set; }
        public string Pat_Name_l { get; set; }
        public DateTime? DOB { get; set; }
        public string Prov_Name_f { get; set; }
        public string Prov_Name_l { get; set; }
        public string MRN { get; set; }
        public int PatientId { get; set; }
        public decimal TotalAmount { get; set; }
        public int AppointmentId { get; set; }
        public string CptCodes { get; set; }
        public string PatientInsuranceId { get; set; }
        public string ClaimMDId { get; set; }
    }
}

