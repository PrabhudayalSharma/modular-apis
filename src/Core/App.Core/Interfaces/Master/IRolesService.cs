using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IRolesService
    {
        Task<AppResponse<RolesDto>> AddRoles(RolesDto model);
        Task<AppResponse<RolesDto>> UpdateRoles(RolesDto model);
        Task<PagedResultDto<RolesDto>> GetRolesList(PageFilterDto model);
        Task<AppResponse<RolesDto>> GetRolesById(int id);
        Task<AppResponse> DeleteRoles(int id);
    }
}