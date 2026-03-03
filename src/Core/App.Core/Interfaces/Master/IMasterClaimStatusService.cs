using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterClaimStatusService
    {
        Task<AppResponse<MasterClaimStatusDto>> AddMasterClaimStatus(MasterClaimStatusDto model);
        Task<AppResponse<MasterClaimStatusDto>> UpdateMasterClaimStatus(MasterClaimStatusDto model);
        Task<PagedResultDto<MasterClaimStatusDto>> GetMasterClaimStatusList(PageFilterDto model);
        Task<AppResponse<MasterClaimStatusDto>> GetMasterClaimStatusById(int id);
        Task<AppResponse> DeleteMasterClaimStatus(int id);
    }
}