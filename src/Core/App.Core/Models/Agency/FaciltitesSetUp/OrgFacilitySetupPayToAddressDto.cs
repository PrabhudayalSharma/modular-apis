namespace App.Core.Models.Agency.FaciltitesSetUp
{
    public class OrgFacilitySetupPayToAddressDto
    {
        public int PayToAddressId { get; set; }
        public int? OrgFacilitiesSetupId { get; set; }
        public int OrganizationId { get; set; }
        public string StreetAddress1 { get; set; } = string.Empty;
        public string StreetAddress2 { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string TimeZone { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
