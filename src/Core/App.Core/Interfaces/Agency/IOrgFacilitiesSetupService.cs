using App.Common.Models;
using App.Core.Models.Agency.FaciltitesSetUp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgFacilitiesSetupService
    {
        Task<AppResponse<OrgFacilitiesSetupDto>> AddUpdateDeleteOrgFacilitiesSetup(OrgFacilitiesSetupDto orgFacilitiesSetupDto);
        Task<PagedResultDto<OrgFacilitiesSetupResponseDto>> GetAllOrgFacilitiesSetupList(PageFilterDto filter, int OrgId);
        Task<AppResponse<OrgFacilitiesSetupResponseDto>> GetOrgFacilitiesSetupById(int organizationId);
        Task<AppResponse<OrgFacilitySetupLocationDto>> AddUpdateDeleteOrgFacilitiesSetupLocations(OrgFacilitySetupLocationDto locationDto);
        Task<PagedResultDto<OrgFacilitiesSetupLocationsResponseDto>> GetAllOrgFacilitiesSetupLocationsList(PageFilterDto request, int OrgId);
        Task<AppResponse<OrgFacilitiesSetupLocationsResponseDto>> GetOrgFacilitiesSetupLocationById(int OrgFacilitySetupLocationsId);
        Task<AppResponse<string>> SetActiveInactiveLocation(SetActiveInactiveLocation request);
        Task<AppResponse<List<OrgFacilitiesAddressListDto>>> GetOrgFacilitiesAddressList(int organizationId);
        ///Task<AppResponse<OrgFacilitySetupPayToAddressDto>> AddUpdateOrgFacilitiesSetupPayToAddress(OrgFacilitySetupPayToAddressDto addressDto);
        //Task<AppResponse<OrgFacilitySetupPayToAddressDto>> GetOrgFacilitiesSetupPayToAddressById(int? PayToAddressId);

        Task<PagedResultDto<OrgFacilitiesSetupLocationsResponseDto>> GetAllOrgLocationsList();
    }
}
