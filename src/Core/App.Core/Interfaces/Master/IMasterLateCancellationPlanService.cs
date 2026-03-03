using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterLateCancellationPlanService
    {
        Task<AppResponse<MasterLateCancellationPlanDto>> AddMasterLateCancellationPlan(MasterLateCancellationPlanDto model);
        Task<AppResponse<MasterLateCancellationPlanDto>> UpdateMasterLateCancellationPlan(MasterLateCancellationPlanDto model);
        Task<PagedResultDto<MasterLateCancellationPlanDto>> GetMasterLateCancellationPlanList(PageFilterDto model);
        Task<AppResponse<MasterLateCancellationPlanDto>> GetMasterLateCancellationPlanById(int id);
        Task<AppResponse> DeleteMasterLateCancellationPlan(int id);
    }
}