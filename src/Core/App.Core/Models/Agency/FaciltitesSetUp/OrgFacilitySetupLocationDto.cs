namespace App.Core.Models.Agency.FaciltitesSetUp
{
    public class OrgFacilitySetupLocationDto
    {
        public int? OrgFacilitySetupLocationsId { get; set; }
        public int OrgFacilitiesSetupId { get; set; }
        public int OrganizationId { get; set; }
        public string? LocationName { get; set; } = string.Empty;

        public string? StreetAddress1 { get; set; } = string.Empty;
        public string? StreetAddress2 { get; set; } = string.Empty;

        public string? ZipCode { get; set; } = string.Empty;
        public string? State { get; set; }
        public int StateId { get; set; }
        public string? City { get; set; } = string.Empty;
        public string? TimeZone { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }

        public string? Npi2 { get; set; }
        public string? CliANumber { get; set; }
        public string? TaxId { get; set; }
        public string? Phone { get; set; }

        public string? SecondaryPhone { get; set; }
        public string? Email { get; set; }
        public string? Fax { get; set; }
        public string? Website { get; set; }

        //PayToAddress
        public string? PayToStreetAddress1 { get; set; } = string.Empty;
        public string? PayToStreetAddress2 { get; set; } = string.Empty;
        public string? PayToZipCode { get; set; } = string.Empty;
        public string? PayToCity { get; set; } = string.Empty;
        public string? PayToState { get; set; }
        public int PayToStateId { get; set; }

        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
