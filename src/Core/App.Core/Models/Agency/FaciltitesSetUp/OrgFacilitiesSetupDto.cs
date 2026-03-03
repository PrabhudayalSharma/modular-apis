namespace App.Core.Models.Agency.FaciltitesSetUp
{
    public class OrgFacilitiesSetupDto
    {
        public int? OrgFacilitiesSetupId { get; set; }
        public int OrganizationId { get; set; }
        public string PracticeName { get; set; } = string.Empty;
        public int PracticeType { get; set; }
        public string TaxId { get; set; } = string.Empty;
        public string NPI2 { get; set; } = string.Empty;
        public string CLIAnumber { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string SecondaryPhone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string StreetAddress1 { get; set; } = string.Empty;
        public string StreetAddress2 { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; }
        public int StateId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        //Pay To Address
        public int? PayToAddressId { get; set; }
        public string? PayToStreetAddress1 { get; set; } = string.Empty;
        public string? PayToStreetAddress2 { get; set; } = string.Empty;
        public string? PayToZipCode { get; set; } = string.Empty;
        public string PayToState { get; set; }
        public string? PayToCity { get; set; } = string.Empty;
        public int PayToStateId { get; set; }
        public string? TimeZone { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }
    }
}
