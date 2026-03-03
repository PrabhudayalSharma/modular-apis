namespace App.Core.Models.Agency.Payers
{
    public class InsuranceCompaniesDto
    {
        public int InsuranceCompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int OrganizationId { get; set; }
        public int InsuranceType { get; set; }
        public string InsuranceTypeName { get; set; } = string.Empty;
        public string AdditionalClaimInfo { get; set; }
        public string TPLCode { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int? State { get; set; }
        public string Fax { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CarrierPayerID { get; set; } = string.Empty;
        public bool DayClubByProvider { get; set; }
        public bool AcceptAssignment { get; set; }
        public bool DisplayInPatientPortal { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public bool IsEDIPayer { get; set; }
        public bool IsPractitionerIsRenderingProvider { get; set; }
        //public string Action { get; set; }
    }
}
