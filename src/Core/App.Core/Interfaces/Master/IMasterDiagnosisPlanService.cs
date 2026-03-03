using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDiagnosisPlanService
    {
        Task<AppResponse<MasterDiagnosisPlanDto>> AddMasterDiagnosisPlan(MasterDiagnosisPlanDto model);
        Task<AppResponse<MasterDiagnosisPlanDto>> UpdateMasterDiagnosisPlan(MasterDiagnosisPlanDto model);
        Task<PagedResultDto<MasterDiagnosisPlanDto>> GetMasterDiagnosisPlanList(PageFilterDto model);
        Task<AppResponse<MasterDiagnosisPlanDto>> GetMasterDiagnosisPlanById(int id);
        Task<AppResponse> DeleteMasterDiagnosisPlan(int id);
    }
}