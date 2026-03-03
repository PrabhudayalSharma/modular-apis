using App.Common.Models;
using App.Core.Models.SuperAdmin;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IOrganizationRequestService
    {
        Task<AppResponse> SaveOrganizationRequest(OrganizationRequestDto organizationRequestsDTO);

        Task<AppResponse<OrganizationRequestDto>> GetRequestDetailById(int id);
        Task<AppResponse> DeleteRequest(int id);
        Task<PagedResultDto<OrganizationRequestDto>> GetRequestList(PageFilterDto pageFilter);
        Task<AppResponse<string>> SetActiveInActive(OrganizationRequestActiveDto activeDto);
    }
}
