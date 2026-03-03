using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class UpdateClaimDetailsDto
    {
        public List<ClaimServiceLines> ClaimServiceLines { get; set; }
        public string? DiagnosisCodePointer1 { get; set; }
        public string? DiagnosisCodePointer2 { get; set; }

        public string? DiagnosisCodePointer3 { get; set; }

        public string? DiagnosisCodePointer4 { get; set; }
        public int ClaimId { get; set; }
        public int AppointmentId { get; set; }
        public int InsuranceCompanyId { get; set; }
        public string ProviderAddress { get; set; }
        public string ProviderCity { get; set; }
        public string ProviderZiCode { get; set; }
        public string TaxId { get; set; }
        public string NPI { get; set; }
        public string PatientInsuranceId { get; set; }
        public bool IsChangeName { get; set; }
        public DateTime DOS { get; set; }
        public string DOB { get; set; }
        public string PatNameForIns { get; set; }
    }

    public class ClaimServiceLines
    {
        public int ClaimServiceLineId { get; set; }

        public int ClaimId { get; set; }
        public int AppointmentTypeId { get; set; }

        public string ServiceCode { get; set; }

        public string? Modifier1 { get; set; }
        public decimal Rate { get; set; }
        public int Unit { get; set; }
        public string? PlaceOfService { get; set; }

        public bool IsPrimary { get; set; }
        public string? AuthorizationNumber { get; set; }
        public int? ClinicianId { get; set; }
    }
}
