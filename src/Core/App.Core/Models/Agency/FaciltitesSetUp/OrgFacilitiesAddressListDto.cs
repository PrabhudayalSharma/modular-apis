namespace App.Core.Models.Agency.FaciltitesSetUp
{
    public class OrgFacilitiesAddressListDto
    {
        public int OrgFacilitySetupLocationsId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
    }
}
