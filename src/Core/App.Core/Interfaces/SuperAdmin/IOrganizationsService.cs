using App.Common.Models;
using App.Core.Models.SuperAdmin.Organizations;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IOrganizationsService
    {
        Task<AppResponse<OrganizationsDto>> AddUpdateDeleteOrganization(OrganizationsDto organizationRequestsDTO);
        Task<PagedResultDto<OrganizationResponseDto>> GetAllOrganizationDetails(PageFilterDto request);
        Task<AppResponse<OrganizationResponseIDDto>> GetOrganizationDetailsById(int organizationId);
        Task<AppResponse<string>> SetActiveInactiveOrganization(SetActiveInactiveOrganization request);
    }
}
