namespace App.Core.Models.Agency.FaciltitesSetUp
{
    public class OrgFacilitiesSetupLocationsResponseDto
    {
        public int? OrgFacilitySetupLocationsId { get; set; }
        public int OrgFacilitiesSetupId { get; set; }
        public int OrganizationId { get; set; }
        public string? LocationName { get; set; } = string.Empty;
        public string? StreetAddress1 { get; set; } = string.Empty;
        public string? Website { get; set; } = string.Empty;

        public string? StreetAddress2 { get; set; } = string.Empty;
        public string? ZipCode { get; set; } = string.Empty;
        public string? State { get; set; }
        public string? City { get; set; } = string.Empty;
        public string? TimeZone { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }
        public string? TaxId { get; set; }
        public string? Npi2 { get; set; }
        public string? CliANumber { get; set; }
        public string? Phone { get; set; }
        public string? SecondaryPhone { get; set; }
        public string? Email { get; set; }
        public string? Fax { get; set; }
        public string? PayToStreetAddress1 { get; set; }
        public string? PayToStreetAddress2 { get; set; }
        public string? PayToZipCode { get; set; }
        public string? PayToState { get; set; }
        public string? PayToCity { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
    public class SetActiveInactiveLocation
    {
        public int OrgFacilitySetupLocationsId { get; set; }
        public bool IsActive { get; set; }
    }
}
