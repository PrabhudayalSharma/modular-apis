using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterMaritalStatusService
    {
        Task<AppResponse<MasterMaritalStatusDto>> AddMasterMaritalStatus(MasterMaritalStatusDto model);
        Task<AppResponse<MasterMaritalStatusDto>> UpdateMasterMaritalStatus(MasterMaritalStatusDto model);
        Task<PagedResultDto<MasterMaritalStatusDto>> GetMasterMaritalStatusList(PageFilterDto model);
        Task<AppResponse<MasterMaritalStatusDto>> GetMasterMaritalStatusById(int id);
        Task<AppResponse> DeleteMasterMaritalStatus(int id);
    }
}